# SmartWarranty – Digital Warranty &amp; Product Lifecycle Management System

SmartWarranty is a database-driven ASP.NET Core MVC application that gives customers a central place to register products, maintain warranty records, store supporting documents, receive expiry reminders, and submit service requests. Administrators can maintain the product catalog, monitor registered customers and warranties, update service requests, and review operational reports.

The application replaces disconnected paper invoices and scattered warranty information with a digital, account-based workflow. Warranty records include start and expiry dates, while the user interface identifies active, expiring-soon, expired, and not-started warranties.

## Key Features

### Customer Module

- Register and authenticate customer accounts.
- Update customer profile information.
- Register products with brand, category, model, serial number, purchase date, and seller details.
- Read supported invoice fields from PDF or image uploads as an optional registration aid; customers review extracted values before saving.
- Register and distinguish manufacturer and extended warranties.
- Track warranty status and remaining time:
  - Active
  - Expiring Soon
  - Expired
  - Not Started
- Upload, view, download, and delete private product documents for supported PDF and image formats.
- Review recognized invoice fields before applying them to product/warranty information.
- Check warranty eligibility from the customer interface.
- Find brand websites, warranty claim pages, support phone numbers, and support email addresses.
- Create service requests for owned products.
- Add or update a warranty claim reference and claim status.
- View service request status history and tracking information.
- Receive in-app notifications for warranties approaching expiry and dismiss/read notifications.
- View customer dashboard metrics and recent products, warranties, and requests.

### Administrator Module

- Authenticate through a separate administrator login.
- View an administrator dashboard with customer, product, warranty, and service-request metrics.
- View registered customers.
- Create, edit, delete, preview, and import brands from CSV.
- Create, edit, delete, preview, and import product categories from CSV.
- Download CSV templates for brand and category imports.
- View all registered products and their associated customer, brand, and category.
- View all warranty records.
- View and update service requests, including status and tracking information.
- Record service status changes in service history.
- View operational counts in the Reports view.
- View catalog support details for configured brands.

## Technology Stack

| Technology | Use |
|---|---|
| C# | Application implementation |
| .NET 8 / ASP.NET Core MVC | Web application framework |
| Entity Framework Core 8.0.11 | Data access and migrations |
| Microsoft SQL Server | Primary database |
| Cookie authentication | Customer and administrator sign-in |
| BCrypt.Net-Next 4.2.0 | Password hashing and verification |
| Razor | Server-rendered views |
| HTML, CSS, JavaScript, Bootstrap, and jQuery | User interface assets |
| PdfPig 0.1.16 | Text extraction from PDFs |
| Docnet.Core 2.6.0 | Scanned-PDF rendering |
| Tesseract 5.2.0 / English language data | OCR for scanned PDFs and images |

The project does not include the Microsoft.AspNetCore.Identity package or Identity role-management tables. Authentication is implemented with ASP.NET Core cookie authentication and application-specific `Customer` and `Administrator` records.

## Project Architecture

SmartWarranty follows the ASP.NET Core MVC pattern.

| Folder | Responsibility |
|---|---|
| `Controllers/` | Handle HTTP requests, authorization, validation, and view data |
| `Models/` | Define persisted entities and domain-related enums |
| `ViewModels/` | Define account, catalog-import, product, warranty, and invoice form models |
| `Views/` | Provide Razor views for public pages, account flows, customer features, and administration |
| `Data/` | Contain `SmartWarrantyDbContext` and startup database initialization |
| `Services/` | Provide authentication, dashboards, document storage, invoice recognition, warranty status, and expiry notifications |
| `Migrations/` | Store EF Core database migrations |
| `Datasets/` | Include sample CSV data for brands and categories |
| `App_Data/uploads/` | Store private uploaded documents and temporary registration invoice drafts |
| `wwwroot/` | Store static CSS, JavaScript, Bootstrap/jQuery assets, and public web assets |

Key services include:

- `AuthService` validates customer and administrator passwords and creates role claims.
- `DashboardService` calculates customer and administrator metrics.
- `DocumentStorageService` manages private files and legacy upload migration.
- `InvoiceRecognitionService` extracts invoice fields locally using PDF text parsing or OCR.
- `WarrantyStatusService` calculates active, expiring, expired, and eligibility states.
- `WarrantyExpiryNotificationFilter` creates and exposes expiry reminders for authenticated customers.

Actual top-level source structure:

```text
SmartWarranty/
├── Controllers/
├── Data/
├── Datasets/
├── Invoice/
├── Migrations/
├── Models/
├── Properties/
├── Services/
├── ViewModels/
├── Views/
├── App_Data/uploads/
├── wwwroot/
├── appsettings.json
├── appsettings.Development.json
├── Program.cs
└── Smartwarranty_2.csproj
```

## Database Design

The EF Core database is `SmartWarrantyDbContext`. It exposes the following entities.

| Entity | Purpose | Important relationships |
|---|---|---|
| `Administrator` | Stores administrator credentials and profile fields | Independent application account entity |
| `Customer` | Stores customer profile and password information | 1:N with `Product`, `ServiceRequest`, and `Notification` |
| `Brand` | Stores brand identity and support details | 1:N with `Product` |
| `ProductCategory` | Stores product category names and descriptions | 1:N with `Product` |
| `Product` | Stores customer-owned product, purchase, model, and serial information | N:1 with `Customer`, `Brand`, and `ProductCategory`; 1:N with `Warranty`, `ProductDocument`, and `ServiceRequest` |
| `Warranty` | Stores manufacturer or extended coverage dates and duration | N:1 with `Product`; 1:N with `ProductDocument` |
| `ProductDocument` | Stores document metadata and private stored filename | N:1 with `Product`; optionally N:1 with `Warranty` |
| `ServiceRequest` | Stores issues, status, tracking, and warranty claim details | N:1 with `Customer` and `Product`; 1:N with `ServiceHistory` |
| `ServiceHistory` | Records status and notes as a service request changes | N:1 with `ServiceRequest` |
| `Notification` | Stores unread and dismissed warranty notifications | N:1 with `Customer`; optionally N:1 with `Warranty` |

Important constraints and behaviors include:

- Customer, administrator, brand, category, product code, serial number, and service request code values have database uniqueness rules where configured.
- A product is deleted with its warranties and documents.
- Deleting a customer cascades to associated products and service requests according to the configured relationships.
- A brand or category cannot be deleted through the admin UI while products reference it.
- A product with existing service requests cannot be deleted.
- Warranty records support `Manufacturer` and `Extended` coverage categories.
- The `ManufacturerWarrantyStatus` product field distinguishes `NeedsConfirmation`, `Confirmed`, and `NoWarranty`.

The project is configured to apply pending migrations automatically during startup. EF Core migrations are also present in the `Migrations/` folder.

## Authentication and Authorization

Authentication uses ASP.NET Core cookie authentication, BCrypt password hashing, and claims rather than ASP.NET Core Identity.

| Role | Access |
|---|---|
| `Customer` | Customer dashboard, products, warranties, documents, support, notifications, and service requests |
| `Admin` | Dashboard, customers, catalog, products, warranties, service requests, support, and reports |

Login flows:

- `/Account/CustomerLogin`
- `/Account/CustomerRegister`
- `/Account/AdminLogin`

The `CustomerController` and `AdminController` are restricted with role authorization:

- Customer actions require the `Customer` role.
- Administrator actions require the `Admin` role.

The authentication service adds `Name`, `Role`, `UserId`, and `UserType` claims to the sign-in cookie. The cookie is configured for a seven-day expiry. Unauthorized users are sent to the configured access-denied page and unauthenticated users are sent to the customer login path.

`DbInitializer` creates an initial administrator record only if no administrator exists. Administrator setup values are implementation defaults and should be reviewed for the target environment before deployment. The README intentionally does not publish credentials.

## Installation and Setup

### Prerequisites

- .NET 8 SDK
- SQL Server or SQL Server LocalDB
- Visual Studio Code
- EF Core CLI tool if you want to apply migrations from the command line

### Steps

1. Clone or copy the repository into a local workspace.

2. Open the project folder in VS Code:

   ```powershell
   code "D:\Pavan\SmartWarranty(Naresh)\SmartWarranty"
   ```

3. Restore the .NET dependencies:

   ```powershell
   cd "D:\Pavan\SmartWarranty(Naresh)\SmartWarranty"
   dotnet restore
   ```

4. Install the EF Core CLI tool only if it is not already available:

   ```powershell
   dotnet tool install --global dotnet-ef --version 8.*
   ```

5. Configure SQL Server and a database connection string as described in the Configuration section.

6. Apply migrations:

   ```powershell
   dotnet ef database update --project Smartwarranty_2.csproj
   ```

   The application also calls `Database.Migrate()` during startup, so pending migrations are applied when the app is started.

7. Review the automatic administrator initialization before first use. No password or secret should be committed or shared in production.

8. Run the application:

   ```powershell
   dotnet run --project Smartwarranty_2.csproj
   ```

9. Open the URL displayed in the terminal. The launch profiles provide `https://localhost:7224` and `http://localhost:5022`, as configured in `Properties/launchSettings.json`.

## Configuration

### SQL Server connection

Update `ConnectionStrings:DefaultConnection` in `appsettings.json` or provide the value through environment configuration. A placeholder configuration may look like:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=<SERVER>;Database=<DATABASE>;Trusted_Connection=True;MultipleActiveResultSets=True;TrustServerCertificate=True"
  }
}
```

For SQL Server authentication, replace the placeholder with the environment-specific server, database, user, and password values. Do not commit production credentials.

Environment variables can override configuration using ASP.NET Core conventions, for example:

```powershell
$env:ConnectionStrings__DefaultConnection="<environment-specific connection string>"
dotnet run --project Smartwarranty_2.csproj
```

The project does not currently include User Secrets configuration setup or external API settings. Invoice and OCR processing run locally and do not require an external API key.

Uploaded files are stored privately under `App_Data/uploads`; uploaded files under `wwwroot/uploads` are legacy storage locations and are migrated by startup logic.

## Application Screenshots

Add screenshots here after running the application locally:

### Login Page

<!-- Placeholder: screenshot of the customer or administrator login page -->

### Registration Page

<!-- Placeholder: screenshot of customer registration -->

### Customer Dashboard

<!-- Placeholder: screenshot of product and warranty metrics -->

### Product Registration

<!-- Placeholder: screenshot of product and optional invoice registration -->

### Warranty Details

<!-- Placeholder: screenshot of warranty status and expiry details -->

### Admin Dashboard

<!-- Placeholder: screenshot of administrator metrics -->

### Brand Management

<!-- Placeholder: screenshot of brand create/edit/import management -->

## Future Enhancements

No future enhancement backlog or roadmap is explicitly implemented or documented in the current source code. Features that are not present should not be treated as part of the current application. When additional planned work is approved, it should be added here only after the implementation scope is identified.

## Author and Project Information

This README documents the SmartWarranty project as implemented in this repository. No author name, qualification, contact address, or external project URL is defined in the reviewed source files, so those details are intentionally not invented.
