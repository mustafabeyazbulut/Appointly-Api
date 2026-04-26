# Appointly API — İlk Faz Kapsamı

> Bu dosya, Appointly çözüm iskeletini oluştururken AI asistanına verilen **orijinal
> spesifikasyonu** kayıt altına alır. Mevcut koddaki kararların "neden böyle yapıldı"
> sorusu için referans olarak tutulmaktadır.
>
> - **Tarih:** 2026-04-26
> - **Sürüm:** 0.1.0 — proje iskeleti, multi-tenant temel, auth, plan/SMS paketi yönetimi.
> - **Bu fazın kapsamı dışında (sonraki fazlar):** Stripe, ödeme akışı, randevular, çalışanlar, SMS gönderimi.

## Spesifikasyondan sonra yapılan iyileştirmeler

Aşağıdaki spesifikasyon başlangıç notudur; o zamandan beri uygulanan ek kararlar:

- Solution dosyası `.sln` yerine yeni **`.slnx`** formatında (`Appointly.slnx`).
- `appsettings.json` içine yazılması istenen sırlar (JWT signing key, DB parolası,
  SuperAdmin parolası) **`dotnet user-secrets`'a taşındı**. `appsettings.json`'da yalnızca
  boş yer tutucular kalır; production'da environment variable / secret manager
  kullanılması beklenir.

---

## Solution

The solution file (Appointly.sln) has been created.
No projects exist yet.

Create and set up the following projects from scratch,
add them to the solution, and configure all project references:

### Projects to create

- `Appointly.API` (ASP.NET Core Web API, .NET 10)
- `Appointly.Application` (Class Library, .NET 10)
- `Appointly.Domain` (Class Library, .NET 10)
- `Appointly.Infrastructure` (Class Library, .NET 10)
- `Appointly.Shared` (Class Library, .NET 10)

### Project references

- API → Application, Infrastructure
- Application → Domain, Shared
- Infrastructure → Application, Domain

### Tech stack

- .NET 10
- PostgreSQL with EF Core (Npgsql)
- ASP.NET Identity + JWT (access token + refresh token)
- Swagger/OpenAPI enabled

### Multi-tenancy strategy

- Schema-per-tenant in PostgreSQL
- Separate `public` schema for platform-level data
- Subdomain-based tenant resolution via `Host` header
  (e.g. `salonname.appointly.com` → resolve tenant from `salonname`)

## Domain entities (`Appointly.Domain`)

### Tenant

- `Id` (Guid)
- `Name`
- `Subdomain`
- `SchemaName`
- `IsActive`
- `CreatedAt`

### AppUser (extends `IdentityUser`)

- `TenantId` (Guid)
- `FullName`

### Plan

- `Id` (Guid)
- `Name` (Starter / Professional)
- `MonthlyPrice` (decimal)
- `MaxEmployees` (int, `-1` = unlimited)
- `MaxAppointmentsPerMonth` (int, `-1` = unlimited)
- `HasSmsAccess` (bool)
- `HasCustomSmsTemplates` (bool)
- `HasReports` (bool)
- `IsActive` (bool)
- `UpdatedAt` (DateTime)

### SmsPackage

- `Id` (Guid)
- `SmsCount` (int)
- `Price` (decimal)
- `IsActive` (bool)
- `UpdatedAt` (DateTime)

### Subscription

- `Id` (Guid)
- `TenantId`
- `PlanId`
- `StartDate`
- `EndDate`
- `Status` (Active, Cancelled, PastDue)
- `StripeSubscriptionId`

### SmsCredit

- `Id` (Guid)
- `TenantId`
- `Amount` (purchased quantity)
- `Remaining` (remaining quantity)
- `PurchasedAt`
- `StripePaymentId`

### SmsUsage

- `Id` (Guid)
- `TenantId`
- `PhoneNumber`
- `SentAt`
- `Type` (Reminder, Confirmation, Custom)
- `IsSuccess`
- `CreditSource` (ExtraCredit)

## Infrastructure (`Appointly.Infrastructure`)

- `AppDbContext` with:
  - Global query filters based on current `TenantId`
  - Dynamic schema switching per tenant
- `ITenantService` interface (in `Appointly.Application`)
- `TenantService` implementation
- `TenantMiddleware`: resolves tenant from subdomain on every request
- EF Core migrations for `public` schema only

## Seed data

### Plans

| Plan         | Monthly Price | Max Employees | Max Appointments / Month | SMS Access            | Reports |
|--------------|---------------|---------------|--------------------------|-----------------------|---------|
| Starter      | 0 TRY         | 1             | 50                       | no                    | no      |
| Professional | 499 TRY       | unlimited     | unlimited                | yes (custom templates)| yes     |

### SMS packages

| SMS  | Price   |
|------|---------|
| 100  | 120 TRY |
| 250  | 280 TRY |
| 500  | 520 TRY |
| 1000 | 950 TRY |

## API endpoints (`Appointly.API`)

### Auth

- `POST /api/auth/register-tenant`
  - Validate subdomain uniqueness
  - Create tenant record in public schema
  - Provision new PostgreSQL schema for tenant
  - Assign Starter plan by default
  - Create admin `AppUser` for the tenant
  - Return access token + refresh token
- `POST /api/auth/login`
  - Return access token + refresh token
- `POST /api/auth/refresh-token`
  - Validate refresh token
  - Return new access token

### Public (no auth required)

- `GET /api/plans` — return all active plans with current prices
- `GET /api/sms-packages` — return all active SMS packages with current prices

### Admin (SuperAdmin role only)

- `GET  /api/admin/plans` — list all plans including inactive ones
- `PUT  /api/admin/plans/{id}` — update name, price, limits, features; set `UpdatedAt` automatically
- `POST /api/admin/plans/{id}/toggle` — activate / deactivate a plan
- `GET  /api/admin/sms-packages` — list all SMS packages including inactive ones
- `PUT  /api/admin/sms-packages/{id}` — update price and quantity; set `UpdatedAt` automatically
- `POST /api/admin/sms-packages/{id}/toggle` — activate / deactivate a package

## Roles

- `SuperAdmin` — platform owner, access to all admin endpoints
- `TenantAdmin` — salon owner, manages their own salon
- `Staff` — salon employee, limited access

## General rules

- Use the **Result pattern** for error handling (no raw exceptions in controllers)
- Add XML comments to all public classes and methods
- `appsettings.json` must have a placeholder for the PostgreSQL connection string
- SuperAdmin credentials must come from `appsettings.json` (not hardcoded) *— sonradan
  user-secrets'a taşındı, yukarıdaki "İyileştirmeler" notuna bakın.*
- **Do not implement** Stripe, payment processing, appointments, employees,
  or any other feature in this phase
