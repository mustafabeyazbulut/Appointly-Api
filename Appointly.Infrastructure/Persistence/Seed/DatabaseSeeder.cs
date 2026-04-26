using Appointly.Domain.Entities;
using Appointly.Domain.Enums;
using Appointly.Infrastructure.Persistence;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Appointly.Infrastructure.Persistence.Seed;

/// <summary>
/// Uygulama ilk ayaga kalkarken varsayilan plan, SMS paketi, rol ve SuperAdmin kullaniciyi olusturur.
/// </summary>
public static class DatabaseSeeder
{
    /// <summary>
    /// Tum seed islemlerini (migration uygulamasi, plan/paket/admin seedi) sirasiyla gerceklestirir.
    /// </summary>
    public static async Task SeedAsync(IServiceProvider services, CancellationToken ct = default)
    {
        using var scope = services.CreateScope();
        var sp = scope.ServiceProvider;

        var db = sp.GetRequiredService<AppDbContext>();
        var config = sp.GetRequiredService<IConfiguration>();
        var roleManager = sp.GetRequiredService<RoleManager<IdentityRole<Guid>>>();
        var userManager = sp.GetRequiredService<UserManager<AppUser>>();

        await db.Database.MigrateAsync(ct);

        await SeedRolesAsync(roleManager);
        await SeedPlansAsync(db, ct);
        await SeedSmsPackagesAsync(db, ct);
        await SeedSuperAdminAsync(config, userManager);
    }

    private static async Task SeedRolesAsync(RoleManager<IdentityRole<Guid>> roleManager)
    {
        foreach (var role in AppRoles.All)
        {
            if (!await roleManager.RoleExistsAsync(role))
            {
                await roleManager.CreateAsync(new IdentityRole<Guid>(role));
            }
        }
    }

    private static async Task SeedPlansAsync(AppDbContext db, CancellationToken ct)
    {
        var now = DateTime.UtcNow;

        if (!await db.Plans.AnyAsync(p => p.Name == "Starter", ct))
        {
            db.Plans.Add(new Plan
            {
                Id = Guid.NewGuid(),
                Name = "Starter",
                MonthlyPrice = 0m,
                MaxEmployees = 1,
                MaxAppointmentsPerMonth = 50,
                HasSmsAccess = false,
                HasCustomSmsTemplates = false,
                HasReports = false,
                IsActive = true,
                UpdatedAt = now
            });
        }

        if (!await db.Plans.AnyAsync(p => p.Name == "Professional", ct))
        {
            db.Plans.Add(new Plan
            {
                Id = Guid.NewGuid(),
                Name = "Professional",
                MonthlyPrice = 499m,
                MaxEmployees = -1,
                MaxAppointmentsPerMonth = -1,
                HasSmsAccess = true,
                HasCustomSmsTemplates = true,
                HasReports = true,
                IsActive = true,
                UpdatedAt = now
            });
        }

        await db.SaveChangesAsync(ct);
    }

    private static async Task SeedSmsPackagesAsync(AppDbContext db, CancellationToken ct)
    {
        var now = DateTime.UtcNow;
        var seeds = new (int Count, decimal Price)[]
        {
            (100, 120m),
            (250, 280m),
            (500, 520m),
            (1000, 950m)
        };

        foreach (var (count, price) in seeds)
        {
            if (!await db.SmsPackages.AnyAsync(p => p.SmsCount == count, ct))
            {
                db.SmsPackages.Add(new SmsPackage
                {
                    Id = Guid.NewGuid(),
                    SmsCount = count,
                    Price = price,
                    IsActive = true,
                    UpdatedAt = now
                });
            }
        }

        await db.SaveChangesAsync(ct);
    }

    private static async Task SeedSuperAdminAsync(IConfiguration config, UserManager<AppUser> userManager)
    {
        var email = config["SuperAdmin:Email"];
        var password = config["SuperAdmin:Password"];
        var fullName = config["SuperAdmin:FullName"] ?? "Super Admin";

        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
        {
            // Yapilandirmada bilgi yoksa SuperAdmin kullanicisi olusturulmaz.
            return;
        }

        var existing = await userManager.FindByEmailAsync(email);
        if (existing is not null) return;

        var user = new AppUser
        {
            Id = Guid.NewGuid(),
            UserName = email,
            Email = email,
            EmailConfirmed = true,
            FullName = fullName,
            TenantId = null
        };

        var result = await userManager.CreateAsync(user, password);
        if (result.Succeeded)
        {
            await userManager.AddToRoleAsync(user, AppRoles.SuperAdmin);
        }
    }
}
