using Appointly.Application.Abstractions.Tenancy;
using Appointly.Domain.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Appointly.Infrastructure.Persistence;

/// <summary>
/// Uygulamanin ana veritabani baglam sinifi.
/// Identity tablolari ile tenant ve platform tablolarini "public" semasinda tutar.
/// Tenant bazli kayitlara global query filter uygular.
/// Sema-basi-tenant icin dinamik sema secimi alt yapisini destekler.
/// </summary>
public class AppDbContext : IdentityDbContext<AppUser, IdentityRole<Guid>, Guid>
{
    /// <summary>Platform verileri (Tenant, Plan, Package, Subscription, SmsCredit vb.) icin sema adi.</summary>
    public const string PublicSchema = "public";

    private readonly ITenantContext? _tenantContext;

    /// <summary>DbContext'i olusturur.</summary>
    public AppDbContext(DbContextOptions<AppDbContext> options, ITenantContext? tenantContext = null)
        : base(options)
    {
        _tenantContext = tenantContext;
    }

    /// <summary>Tenant kayitlari.</summary>
    public DbSet<Tenant> Tenants => Set<Tenant>();

    /// <summary>Plan kayitlari.</summary>
    public DbSet<Plan> Plans => Set<Plan>();

    /// <summary>SMS paket kayitlari.</summary>
    public DbSet<SmsPackage> SmsPackages => Set<SmsPackage>();

    /// <summary>Abonelik kayitlari.</summary>
    public DbSet<Subscription> Subscriptions => Set<Subscription>();

    /// <summary>SMS kontor kayitlari.</summary>
    public DbSet<SmsCredit> SmsCredits => Set<SmsCredit>();

    /// <summary>SMS kullanim kayitlari.</summary>
    public DbSet<SmsUsage> SmsUsages => Set<SmsUsage>();

    /// <summary>Model yapilandirmasini yapar.</summary>
    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        // Tum platform tablolari public semasinda tutulur.
        builder.HasDefaultSchema(PublicSchema);

        // Identity tablolari da public semasinda.
        builder.Entity<AppUser>().ToTable("Users", PublicSchema);
        builder.Entity<IdentityRole<Guid>>().ToTable("Roles", PublicSchema);
        builder.Entity<IdentityUserRole<Guid>>().ToTable("UserRoles", PublicSchema);
        builder.Entity<IdentityUserClaim<Guid>>().ToTable("UserClaims", PublicSchema);
        builder.Entity<IdentityUserLogin<Guid>>().ToTable("UserLogins", PublicSchema);
        builder.Entity<IdentityRoleClaim<Guid>>().ToTable("RoleClaims", PublicSchema);
        builder.Entity<IdentityUserToken<Guid>>().ToTable("UserTokens", PublicSchema);

        // Tenant
        builder.Entity<Tenant>(e =>
        {
            e.ToTable("Tenants");
            e.HasKey(x => x.Id);
            e.Property(x => x.Name).HasMaxLength(200).IsRequired();
            e.Property(x => x.Subdomain).HasMaxLength(63).IsRequired();
            e.Property(x => x.SchemaName).HasMaxLength(63).IsRequired();
            e.HasIndex(x => x.Subdomain).IsUnique();
            e.HasIndex(x => x.SchemaName).IsUnique();
        });

        // AppUser - TenantId tenant bazli filtreleme icin
        builder.Entity<AppUser>(e =>
        {
            e.Property(x => x.FullName).HasMaxLength(200).IsRequired();
            e.Property(x => x.RefreshToken).HasMaxLength(500);
            e.HasIndex(x => x.TenantId);
        });

        // Plan
        builder.Entity<Plan>(e =>
        {
            e.ToTable("Plans");
            e.HasKey(x => x.Id);
            e.Property(x => x.Name).HasMaxLength(100).IsRequired();
            e.Property(x => x.MonthlyPrice).HasColumnType("numeric(18,2)");
            e.HasIndex(x => x.Name).IsUnique();
        });

        // SmsPackage
        builder.Entity<SmsPackage>(e =>
        {
            e.ToTable("SmsPackages");
            e.HasKey(x => x.Id);
            e.Property(x => x.Price).HasColumnType("numeric(18,2)");
        });

        // Subscription
        builder.Entity<Subscription>(e =>
        {
            e.ToTable("Subscriptions");
            e.HasKey(x => x.Id);
            e.HasIndex(x => x.TenantId);
            e.HasIndex(x => x.PlanId);
            e.Property(x => x.Status).HasConversion<int>();
            e.Property(x => x.StripeSubscriptionId).HasMaxLength(200);
        });

        // SmsCredit
        builder.Entity<SmsCredit>(e =>
        {
            e.ToTable("SmsCredits");
            e.HasKey(x => x.Id);
            e.HasIndex(x => x.TenantId);
            e.Property(x => x.StripePaymentId).HasMaxLength(200);
        });

        // SmsUsage
        builder.Entity<SmsUsage>(e =>
        {
            e.ToTable("SmsUsages");
            e.HasKey(x => x.Id);
            e.HasIndex(x => x.TenantId);
            e.Property(x => x.PhoneNumber).HasMaxLength(32).IsRequired();
            e.Property(x => x.Type).HasConversion<int>();
            e.Property(x => x.CreditSource).HasConversion<int>();
        });

        // Tenant bazli global query filtreleri:
        // Yalnizca cozulmus tenant varsa kendi kayitlarini gosterir.
        // Tenant yok ise (ornegin platform-level islemler) tum kayitlari serbest birakir.
        builder.Entity<Subscription>()
            .HasQueryFilter(s => _tenantContext == null || !_tenantContext.HasTenant || s.TenantId == _tenantContext.TenantId);

        builder.Entity<SmsCredit>()
            .HasQueryFilter(s => _tenantContext == null || !_tenantContext.HasTenant || s.TenantId == _tenantContext.TenantId);

        builder.Entity<SmsUsage>()
            .HasQueryFilter(s => _tenantContext == null || !_tenantContext.HasTenant || s.TenantId == _tenantContext.TenantId);

        builder.Entity<AppUser>()
            .HasQueryFilter(u => _tenantContext == null || !_tenantContext.HasTenant || u.TenantId == _tenantContext.TenantId);
    }
}
