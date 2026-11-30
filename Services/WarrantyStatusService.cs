using SmartWarranty_2.Models;

namespace SmartWarranty_2.Services;

public static class WarrantyStatusService
{
    public const int ExpiringSoonThresholdDays = 30;

    public static string GetStatus(Warranty warranty)
    {
        return GetStatus(warranty.StartDate, warranty.ExpiryDate);
    }

    public static string GetStatus(DateTime startDate, DateTime expiryDate)
    {
        var today = DateTime.UtcNow.Date;
        startDate = startDate.Date;
        expiryDate = expiryDate.Date;

        if (expiryDate < today)
        {
            return "Expired";
        }

        if (startDate > today)
        {
            return "Not Started";
        }

        if (expiryDate <= today.AddDays(ExpiringSoonThresholdDays))
        {
            return "Expiring Soon";
        }

        return "Active";
    }

    public static bool IsEligible(Warranty warranty)
    {
        var today = DateTime.UtcNow.Date;
        return warranty.StartDate.Date <= today && warranty.ExpiryDate.Date >= today;
    }

    public static string GetTimeRemainingLabel(Warranty warranty)
    {
        return GetTimeRemainingLabel(warranty.StartDate, warranty.ExpiryDate);
    }

    public static string GetTimeRemainingLabel(DateTime startDate, DateTime expiryDate)
    {
        var today = DateTime.UtcNow.Date;
        startDate = startDate.Date;
        expiryDate = expiryDate.Date;

        if (expiryDate < today)
        {
            return FormatDayCount((today - expiryDate).Days, "Expired ", " ago");
        }

        if (startDate > today)
        {
            return FormatDayCount((startDate - today).Days, "Starts in ", string.Empty);
        }

        var daysRemaining = (expiryDate - today).Days;
        return daysRemaining == 0
            ? "Expires today"
            : FormatDayCount(daysRemaining, string.Empty, " left");
    }

    public static Warranty? GetApplicableWarranty(IEnumerable<Warranty> warranties, DateTime? asOfDate = null)
    {
        var today = (asOfDate ?? DateTime.UtcNow).Date;
        var records = warranties.ToList();

        return records
            .Where(w => w.StartDate.Date <= today && w.ExpiryDate.Date >= today)
            .OrderByDescending(w => w.StartDate.Date)
            .ThenByDescending(w => w.ExpiryDate.Date)
            .FirstOrDefault()
            ?? records
                .Where(w => w.StartDate.Date > today)
                .OrderBy(w => w.StartDate.Date)
                .ThenBy(w => w.ExpiryDate.Date)
                .FirstOrDefault()
            ?? records
                .OrderByDescending(w => w.ExpiryDate.Date)
                .ThenByDescending(w => w.StartDate.Date)
                .FirstOrDefault();
    }

    public static (DateTime StartDate, DateTime ExpiryDate)? GetContinuousCoveragePeriod(
        IEnumerable<Warranty> warranties,
        Warranty applicableWarranty)
    {
        DateTime? periodStart = null;
        DateTime? periodEnd = null;
        var containsApplicableWarranty = false;

        foreach (var warranty in warranties.OrderBy(w => w.StartDate.Date).ThenBy(w => w.ExpiryDate.Date))
        {
            var startDate = warranty.StartDate.Date;
            var expiryDate = warranty.ExpiryDate.Date;
            var isConnected = periodEnd.HasValue
                && (startDate <= periodEnd.Value
                    || (periodEnd.Value < DateTime.MaxValue.Date && startDate == periodEnd.Value.AddDays(1)));

            if (!periodStart.HasValue || !isConnected)
            {
                if (containsApplicableWarranty)
                {
                    return (periodStart!.Value, periodEnd!.Value);
                }

                periodStart = startDate;
                periodEnd = expiryDate;
                containsApplicableWarranty = warranty.Id == applicableWarranty.Id;
                continue;
            }

            if (expiryDate > periodEnd!.Value)
            {
                periodEnd = expiryDate;
            }

            containsApplicableWarranty |= warranty.Id == applicableWarranty.Id;
        }

        return containsApplicableWarranty && periodStart.HasValue && periodEnd.HasValue
            ? (periodStart.Value, periodEnd.Value)
            : null;
    }

    private static string FormatDayCount(int days, string prefix, string suffix)
    {
        var unit = days == 1 ? "day" : "days";
        return $"{prefix}{days} {unit}{suffix}";
    }
}
