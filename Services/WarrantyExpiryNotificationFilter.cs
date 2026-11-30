using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using SmartWarranty_2.Data;
using SmartWarranty_2.Models;

namespace SmartWarranty_2.Services;

public sealed class WarrantyExpiryNotificationFilter : IAsyncActionFilter
{
    private const string ServiceRequestReminderTitlePrefix = "Service request follow-up: ";
    private static readonly TimeSpan ServiceRequestReminderDelay = TimeSpan.FromDays(3);

    private readonly SmartWarrantyDbContext _context;
    private readonly ILogger<WarrantyExpiryNotificationFilter> _logger;

    public WarrantyExpiryNotificationFilter(
        SmartWarrantyDbContext context,
        ILogger<WarrantyExpiryNotificationFilter> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
    {
        var customerIdValue = context.HttpContext.User.FindFirstValue("UserId");
        if (int.TryParse(customerIdValue, out var customerId))
        {
            var now = DateTime.UtcNow;
            var today = now.Date;
            var lastReminderDate = today.AddDays(WarrantyStatusService.ExpiringSoonThresholdDays);
            var expiringWarranties = await _context.Warranties
                .Where(w => w.Product.CustomerId == customerId
                    && w.StartDate <= today
                    && w.ExpiryDate >= today
                    && w.ExpiryDate < lastReminderDate.AddDays(1))
                .Select(w => new { w.Id, ProductName = w.Product.Name, w.ExpiryDate })
                .ToListAsync();

            var warrantyIds = expiringWarranties.Select(w => w.Id).ToArray();
            var existingReminderIds = new HashSet<int>();
            if (warrantyIds.Length > 0)
            {
                var existingReminderIdList = await _context.Notifications
                    .Where(n => n.CustomerId == customerId && n.WarrantyId.HasValue && warrantyIds.Contains(n.WarrantyId.Value))
                    .Select(n => n.WarrantyId!.Value)
                    .ToListAsync();
                existingReminderIds = existingReminderIdList.ToHashSet();
            }

            foreach (var warranty in expiringWarranties.Where(w => !existingReminderIds.Contains(w.Id)))
            {
                _context.Notifications.Add(new Notification
                {
                    CustomerId = customerId,
                    WarrantyId = warranty.Id,
                    Title = "Warranty expiring soon",
                    Message = $"{warranty.ProductName} warranty expires on {warranty.ExpiryDate:d}.",
                    CreatedAt = DateTime.UtcNow
                });
            }

            if (_context.ChangeTracker.HasChanges())
            {
                try
                {
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateException exception) when (IsUniqueConstraintViolation(exception))
                {
                    foreach (var entry in _context.ChangeTracker.Entries<Notification>()
                                 .Where(entry => entry.State == EntityState.Added))
                    {
                        entry.State = EntityState.Detached;
                    }

                    _logger.LogDebug(exception, "A warranty reminder was created by a concurrent request.");
                }
            }

            await CreateServiceRequestFollowUpNotificationsAsync(customerId, now);

            var activeNotifications = await _context.Notifications
                .Where(n => n.CustomerId == customerId
                    && !n.IsRead
                    && (n.WarrantyId == null
                        || (n.Warranty != null
                            && n.Warranty.ExpiryDate >= today
                            && n.Warranty.ExpiryDate < lastReminderDate.AddDays(1))))
                .OrderByDescending(n => n.CreatedAt)
                .ToListAsync();

            if (context.Controller is Controller controller)
            {
                controller.ViewData["ActiveNotifications"] = activeNotifications;
            }
        }

        await next();
    }

    private async Task CreateServiceRequestFollowUpNotificationsAsync(int customerId, DateTime now)
    {
        var reminderCutoff = now.Subtract(ServiceRequestReminderDelay);
        var dueRequests = await _context.ServiceRequests
            .Where(s => s.CustomerId == customerId
                && s.CreatedAt <= reminderCutoff
                && s.Status != "Resolved"
                && s.Status != "Closed")
            .Select(s => new
            {
                s.ServiceRequestCode,
                ProductName = s.Product.Name,
                BrandName = s.Product.Brand.Name
            })
            .ToListAsync();

        if (dueRequests.Count == 0)
        {
            return;
        }

        var reminderTitles = dueRequests
            .Select(request => ServiceRequestReminderTitlePrefix + request.ServiceRequestCode)
            .Distinct()
            .ToArray();
        var existingReminderTitles = await _context.Notifications
            .Where(n => n.CustomerId == customerId && reminderTitles.Contains(n.Title))
            .Select(n => n.Title)
            .ToListAsync();
        var existingTitles = existingReminderTitles.ToHashSet();
        var reminders = dueRequests
            .Where(request => !existingTitles.Contains(ServiceRequestReminderTitlePrefix + request.ServiceRequestCode))
            .Select(request => new Notification
            {
                CustomerId = customerId,
                Title = ServiceRequestReminderTitlePrefix + request.ServiceRequestCode,
                Message = $"It has been 3 days since you submitted service request {request.ServiceRequestCode} for {request.ProductName}. If it is still unresolved, contact {request.BrandName} through Manufacturer Support and follow up.",
                CreatedAt = now
            })
            .ToList();

        if (reminders.Count > 0)
        {
            _context.Notifications.AddRange(reminders);
            await _context.SaveChangesAsync();
        }
    }

    private static bool IsUniqueConstraintViolation(DbUpdateException exception) =>
        exception.InnerException is SqlException sqlException
        && (sqlException.Number == 2601 || sqlException.Number == 2627);
}
