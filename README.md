# SmartWarranty

SmartWarranty is an ASP.NET Core MVC application for recording customer-owned products, their warranty coverage and supporting documents, and product service requests. It brings warranty dates, invoices, manufacturer support details, and service-request updates together in one account-based application.

The project addresses the practical problem of keeping product and warranty information in scattered paperwork or separate records. Customers can register products, review warranty coverage, and keep documents together; administrators can maintain the product catalog and review customer, warranty, and service-request information.

## Key Features

### Customer

- **Account registration and sign-in:** Register with profile details and sign in using a username or email address. Customer passwords are stored as BCrypt hashes.
- **Product registration:** Record product, brand, category, model, serial number, purchase date, and seller. A customer can enter a brand that is not already in the catalog.
- **Invoice-assisted registration:** Upload a PDF or supported image to extract suggested product, purchase, and warranty details. The customer reviews and corrects suggestions before saving; extraction does not automatically confirm warranty terms.
- **Warranty tracking:** Record manufacturer and extended warranties, view coverage dates and time remaining, and check eligibility. Statuses are calculated as `Active`, `Expiring Soon`, `Expired`, or `Not Started`; the expiring-soon window is 30 days.
- **Warranty documents:** An extended-warranty invoice is required when adding extended coverage. Other product documents can be uploaded, viewed, downloaded, and deleted.
- **Private document storage:** Supported files are PDF, JPG/JPEG, PNG, and WebP, up to 5 MB per upload. Files are stored outside the public web root in `App_Data/uploads`.
- **Manufacturer support:** View the website, warranty-claim URL, phone number, and email recorded for a brand.
- **Service requests:** Submit a request for one of the customer's products, add a claim reference, report progress/claim status, and review request history and tracking information.
- **In-app notifications:** See and dismiss warranty-expiry reminders, service-request submission notices, and follow-up reminders for unresolved requests. These are application notifications, not email or SMS messages.
- **Dashboard and profile:** Review product, warranty, and service-request summaries and update profile details.

### Administrator

- **Dashboard and reports:** View counts for customers, products, warranties, warranty statuses, and service requests.
- **Customer and product views:** Review registered customers and products with their related brand and category.
- **Warranty view:** Review registered warranty records.
- **Brand and category catalog:** Create, edit, and delete brands and categories. Records in use by products cannot be deleted.
- **CSV catalog import:** Download templates, preview and validate brand/category CSV files, and import catalog entries. Brand and category imports accept files up to 1 MB and at most 2,000 data rows.
- **Service-request management:** Review requests and update their status and tracking information. Status changes are recorded in service history.
- **Manufacturer support details:** Review the support information configured for brands.

## Technology Stack

| Area | Technologies used |
|---|---|
| Application framework | .NET 8, ASP.NET Core MVC |
| Backend language | C# |
| Views and frontend | Razor, HTML, CSS, JavaScript, Bootstrap, jQuery |
| Client-side validation | jQuery Validation and jQuery Validation Unobtrusive |
| Database | Microsoft SQL Server |
| ORM and migrations | Entity Framework Core SQL Server, Design, and Tools packages (8.0.11) |
| Authentication | ASP.NET Core cookie authentication, role claims, BCrypt.Net-Next 4.2.0 |
| PDF text extraction | PdfPig 0.1.16 |
| Scanned PDF rendering | Docnet.Core 2.6.0 |
| Image/PDF OCR | Tesseract 5.2.0 with Tesseract.Data.English 4.0.0 |
| Image support | System.Drawing.Common 8.0.11 |
| Fonts | DM Sans and Manrope loaded from Google Fonts in the shared layout |

Authentication uses application-specific `Customer` and `Administrator` records. The project does **not** use ASP.NET Core Identity or Identity role/user tables.

## System Architecture

SmartWarranty uses the ASP.NET Core MVC request pattern. Controllers receive HTTP requests, check authorization and input, and coordinate persistence and service operations. Razor views render HTML using models or view models. `SmartWarrantyDbContext` maps the persisted entities to SQL Server through Entity Framework Core. Services provide focused functionality such as authentication, dashboard metrics, document storage, invoice recognition, and warranty reminders.

```mermaid
flowchart LR
    Browser[Browser]
    Controllers[ MVC Controllers ]
    ViewModels[ViewModels and validation]
    Views[Razor Views]
    Services[Application services and action filter]
    DbContext[SmartWarrantyDbContext]
    Database[(SQL Server)]
    Files[Private files in App_Data/uploads]
    Recognition[Local PDF parsing and OCR]

    Browser --> Controllers
    Controllers --> ViewModels
    Controllers --> Views
    Views --> Browser
    Controllers --> Services
    Controllers --> DbContext
    Services --> DbContext
    DbContext --> Database
    Services --> Files
    Services --> Recognition
```

The application also serves static frontend assets from `wwwroot`. Customer actions run through `WarrantyExpiryNotificationFilter`, which checks for relevant reminders and makes active notifications available to the views.

## Project Structure

The web project and this README are in the `SmartWarranty/` directory. The tree below describes the application source and shipped data/assets; generated `bin/` and `obj/` build outputs are not shown.

```text
SmartWarranty/
├── App_Data/
│   └── uploads/                    # Private uploaded files and registration drafts
├── Controllers/
│   ├── AccountController.cs        # Registration, login, logout, access denied
│   ├── AdminController.cs          # Catalog, reporting, and request administration
│   ├── CustomerController.cs       # Customer product, warranty, document, and request flows
│   └── HomeController.cs           # Public pages and error view
├── Data/
│   ├── DbInitializer.cs            # Database initialization and administrator seed
│   └── SmartWarrantyDbContext.cs   # EF Core entities, indexes, and relationships
├── Datasets/
│   ├── Brands.csv
│   └── Categories.csv
├── Invoice/                        # Sample invoice PDFs
├── Migrations/
│   ├── 20261117053909_InitialCreate.cs
│   ├── 20261117053909_InitialCreate.Designer.cs
│   ├── 20261123091139_WarrantyClaimAndExpiryNotifications.cs
│   ├── 20261123091139_WarrantyClaimAndExpiryNotifications.Designer.cs
│   ├── 20261126045718_AddProductWarrantyInformationStatus.cs
│   ├── 20261126045718_AddProductWarrantyInformationStatus.Designer.cs
│   ├── 20261126053208_AddWarrantyCoverageCategoriesAndInvoices.cs
│   ├── 20261126053208_AddWarrantyCoverageCategoriesAndInvoices.Designer.cs
│   └── SmartWarrantyDbContextModelSnapshot.cs
├── Models/
│   ├── Administrator.cs
│   ├── Brand.cs
│   ├── Customer.cs
│   ├── ErrorViewModel.cs
│   ├── Notification.cs
│   ├── Product.cs
│   ├── ProductCategory.cs
│   ├── ProductDocument.cs
│   ├── ServiceHistory.cs
│   ├── ServiceRequest.cs
│   └── Warranty.cs
├── Properties/
│   └── launchSettings.json         # Local HTTP/HTTPS launch profiles
├── Services/
│   ├── AuthService.cs
│   ├── DashboardService.cs
│   ├── DocumentStorageService.cs
│   ├── InvoiceRecognitionService.cs
│   ├── WarrantyExpiryNotificationFilter.cs
│   └── WarrantyStatusService.cs
├── ViewModels/
│   ├── AccountViewModels.cs
│   ├── CatalogImportViewModels.cs
│   └── ProductViewModels.cs
├── Views/
│   ├── Account/
│   │   ├── AccessDenied.cshtml
│   │   ├── AdminLogin.cshtml
│   │   ├── CustomerLogin.cshtml
│   │   └── CustomerRegister.cshtml
│   ├── Admin/
│   │   ├── BrandImportPreview.cshtml
│   │   ├── Brands.cshtml
│   │   ├── Categories.cshtml
│   │   ├── CategoryImportPreview.cshtml
│   │   ├── Customers.cshtml
│   │   ├── Dashboard.cshtml
│   │   ├── Products.cshtml
│   │   ├── Reports.cshtml
│   │   ├── ServiceRequests.cshtml
│   │   ├── Support.cshtml
│   │   └── Warranties.cshtml
│   ├── Customer/
│   │   ├── AddWarranty.cshtml
│   │   ├── CreateServiceRequest.cshtml
│   │   ├── Dashboard.cshtml
│   │   ├── Documents.cshtml
│   │   ├── Eligibility.cshtml
│   │   ├── ManufacturerSupport.cshtml
│   │   ├── Notifications.cshtml
│   │   ├── Products.cshtml
│   │   ├── Profile.cshtml
│   │   ├── RegisterProduct.cshtml
│   │   ├── ReviewInvoice.cshtml
│   │   ├── ServiceHistory.cshtml
│   │   ├── ServiceRequests.cshtml
│   │   ├── UploadDocument.cshtml
│   │   └── Warranties.cshtml
│   ├── Home/
│   │   ├── About.cshtml
│   │   ├── Contact.cshtml
│   │   ├── Features.cshtml
│   │   ├── HowItWorks.cshtml
│   │   ├── Index.cshtml
│   │   └── Privacy.cshtml
│   ├── Shared/
│   │   ├── Error.cshtml
│   │   ├── _Layout.cshtml
│   │   ├── _Layout.cshtml.css
│   │   └── _ValidationScriptsPartial.cshtml
│   ├── _ViewImports.cshtml
│   └── _ViewStart.cshtml
├── wwwroot/
│   ├── css/site.css
│   ├── js/site.js
│   └── lib/                        # Bootstrap, jQuery, and validation assets
├── appsettings.json
├── appsettings.Development.json
├── Program.cs                      # Dependency registration and HTTP pipeline
├── Smartwarranty_2.csproj
├── SmartWarranty_Project_Presentation.pptx
├── SmartWarranty_Project_Presentation_Corrected.pptx
└── README.md
```

`Views/Admin/`, `Views/Customer/`, and `Views/Home/` contain the corresponding Razor screens described above. `Invoice/` contains sample PDFs; invoice recognition is performed by the application services, not by an external API.

## Database Design

The EF Core context is `SmartWarrantyDbContext`. The SQL Server connection in the checked-in `appsettings.json` names the database `SmartWarrantyDbs`. Change it for the target environment as described under [Configuration](#configuration).

| Entity/table | Purpose and relationships |
|---|---|
| `Administrator` / `Administrators` | Administrator login and profile record; separate from customer records. |
| `Customer` / `Customers` | Customer profile and password hash. A customer has products, service requests, and notifications. |
| `Brand` / `Brands` | Brand name and manufacturer support details. A brand has products. |
| `ProductCategory` / `ProductCategories` | Product category name and description. A category has products. |
| `Product` / `Products` | Customer-owned product and purchase information; belongs to one customer, brand, and category. Has warranties, documents, and service requests. |
| `Warranty` / `Warranties` | Manufacturer or extended coverage dates and duration; belongs to a product and can have documents. |
| `ProductDocument` / `ProductDocuments` | File metadata for a product document; belongs to a product and can optionally reference a warranty. The file itself is stored on disk. |
| `ServiceRequest` / `ServiceRequests` | Customer's product issue, status, claim reference, and tracking information; belongs to a customer and product and has service-history entries. |
| `ServiceHistory` / `ServiceHistories` | Status and notes recorded for a service request. |
| `Notification` / `Notifications` | Customer notification; may optionally reference a warranty. A warranty can have at most one linked notification. |

```mermaid
erDiagram
    CUSTOMER ||--o{ PRODUCT : owns
    BRAND ||--o{ PRODUCT : identifies
    PRODUCT_CATEGORY ||--o{ PRODUCT : categorizes
    PRODUCT ||--o{ WARRANTY : has
    PRODUCT ||--o{ PRODUCT_DOCUMENT : stores
    WARRANTY o|--o{ PRODUCT_DOCUMENT : documents
    CUSTOMER ||--o{ SERVICE_REQUEST : submits
    PRODUCT ||--o{ SERVICE_REQUEST : concerns
    SERVICE_REQUEST ||--o{ SERVICE_HISTORY : records
    CUSTOMER ||--o{ NOTIFICATION : receives
    WARRANTY o|--o| NOTIFICATION : may_trigger
```

Important database rules include unique indexes for usernames/emails, brand/category names, product codes/serial numbers, and service-request codes. A filtered unique index permits at most one manufacturer warranty per product and at most one notification per non-null warranty ID. Customer products, service requests, and notifications cascade from the customer; warranties and product documents cascade from products; service history cascades from its request. Brand/category deletion and product deletion when service requests exist are restricted by application/database rules. Warranty-document and notification-warranty relationships use non-cascade delete behavior.

The migrations in `Migrations/` create the initial schema and subsequently add warranty claims/expiry notifications, manufacturer-warranty information status, warranty coverage categories, and invoice/document relationships. `Program.cs` applies pending migrations at application startup.

## Authentication and Authorization

- Customer registration is available at `/Account/CustomerRegister`; the user submits profile information, username, password, and password confirmation. Login at `/Account/CustomerLogin` accepts a username or email and password.
- Administrator login is available at `/Account/AdminLogin`.
- `AuthService` looks up account records and verifies BCrypt password hashes. Successful sign-in creates a persistent authentication cookie with `Name`, `Role`, `UserId`, and `UserType` claims; the configured lifetime is seven days.
- `CustomerController` requires the `Customer` role, and `AdminController` requires the `Admin` role. The roles are claims used by ASP.NET Core authorization, not Identity roles in an Identity database.
- Unauthenticated requests use the configured customer login path; unauthorized access uses `/Account/AccessDenied`.
- `DbInitializer` seeds an initial administrator only when the administrator table is empty. The bootstrap account values are hard-coded in the initializer rather than read from configuration. Review and replace these defaults before using the application outside a local development environment; credentials are intentionally not reproduced here.

There is no implemented email verification, password reset, or administrator-management workflow.

## Application Workflows

### Customer

1. Register an account and sign in.
2. Register a product manually, or upload an invoice first to prefill suggested values. The supported invoice extensions are PDF, JPG/JPEG, PNG, and WebP; the maximum upload is 5 MB.
3. Review/correct the suggested product and warranty values. If the manufacturer warranty is confirmed, the product registration can create its warranty record; the customer can also indicate that warranty information needs confirmation or that no manufacturer warranty exists.
4. Add warranty coverage later. Manufacturer coverage is limited to one record per product. Extended coverage must start after the manufacturer warranty expiry when one exists, may not overlap existing coverage, and requires an invoice.
5. View warranty status, eligibility, and expiry. The application calculates the expiry date from the entered start date and duration. Invoice text extraction is local: PDF text is parsed first; scanned PDFs are rendered for OCR, and image uploads are processed with Tesseract. Scanned-PDF OCR requires Windows 6.1 or later. Extracted values are suggestions for customer review.
6. Upload other documents for a registered product and access them through customer-authorized document actions.
7. Submit a service request for an owned product, track its status/history, and update claim-related details. Customers can report progress and claim status; administrators can update request status and tracking information.
8. Review and dismiss in-app notifications. Warranty reminders cover the 30-day expiring-soon window; unresolved service requests can receive a follow-up reminder after three days when the customer's pages are accessed.

### Administrator

1. Sign in through the administrator login.
2. Review dashboard metrics and customer/product/warranty lists.
3. Maintain brands and categories individually or use the CSV template → preview → import flow.
4. Review service requests and update status/tracking information; each administrator status update is recorded in service history.
5. Review the report counts and brand support information.

## Installation and Setup

### Prerequisites

- .NET 8 SDK.
- A reachable Microsoft SQL Server instance. The checked-in default uses SQL Server on `localhost` with Windows integrated authentication.
- `dotnet-ef` 8.0.11 if you want to run the migration command manually. It can be installed as a global tool; EF Core Tools is already referenced by the project.
- PowerShell for the command examples below. Visual Studio Code is optional.

### Steps

1. Clone the repository using its repository URL, then move into the application directory. The application project is nested under `SmartWarranty/`:

   ```powershell
   git clone <repository-url> <clone-directory>
   Set-Location .\<clone-directory>\SmartWarranty
   ```

2. Restore the project:

   ```powershell
   dotnet restore .\Smartwarranty_2.csproj
   ```

3. Configure `ConnectionStrings:DefaultConnection` as described in [Configuration](#configuration).

4. If `dotnet-ef` is not installed, install the version matching the project:

   ```powershell
   dotnet tool install --global dotnet-ef --version 8.0.11
   ```

5. Apply the migrations explicitly (optional because pending migrations are also applied at startup):

   ```powershell
   dotnet ef database update --project .\Smartwarranty_2.csproj
   ```

6. Run the application:

   ```powershell
   dotnet run --project .\Smartwarranty_2.csproj
   ```

The project targets `net8.0`. The launch settings define `http://localhost:5022` and `https://localhost:7224`; use the URL printed by `dotnet run`.

## Configuration

`appsettings.json` defines `ConnectionStrings:DefaultConnection`, logging levels, and `AllowedHosts`. The configured connection string uses a local SQL Server instance, Windows integrated authentication, and the database name `SmartWarrantyDbs`. The exact connection details should be changed to match the deployment environment.

To supply a different connection string for the current PowerShell session, use the standard ASP.NET Core environment-variable key format:

```powershell
$env:ConnectionStrings__DefaultConnection = "Server=<server>;Database=<database>;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True;"
dotnet run --project .\Smartwarranty_2.csproj
```

Use the authentication options appropriate for the SQL Server environment. Do not commit passwords or production connection details. The project does not configure User Secrets or external API keys. Invoice recognition runs locally and uses the English Tesseract data included through the project dependency.

Uploaded files and short-lived registration invoice drafts are stored below `App_Data/uploads`; old registration drafts are cleaned up at startup. Legacy files found under `wwwroot/uploads` are migrated to private storage, and direct requests to `/uploads` are blocked.

## Screenshots

Screenshots are optional. Add real screenshots captured from a running application; none are included here.

| Screen | Screenshot |
|---|---|
| Customer login/registration | _Add screenshot here_ |
| Customer dashboard and products | _Add screenshot here_ |
| Warranty and document management | _Add screenshot here_ |
| Service requests | _Add screenshot here_ |
| Administrator dashboard and catalog | _Add screenshot here_ |

## Future Enhancements

The accompanying project analysis identifies the following as proposed work. None of these capabilities is implemented in the current application:

- AI-assisted invoice extraction and richer recognition confidence/review tools.
- Configurable scheduled warranty reminders beyond the current in-app, customer-request-triggered reminders.
- Manufacturer data lookup integration.
- Expanded analytics and reporting.

## Author and Project Information

The project is titled **SmartWarranty – Digital Warranty & Product Lifecycle Management System**. No author name or external project URL is identified in the application source/configuration reviewed for this README.
