using Appointly.Application.Abstractions.Tenancy;
using Appointly.Domain.Entities;
using Appointly.Infrastructure.Persistence;
using Appointly.Shared.Results;
using Microsoft.EntityFrameworkCore;

namespace Appointly.Infrastructure.Tenancy;

/// <summary>
/// Tenant arama ve yeni tenant (+ PostgreSQL semasi) olusturma islemlerini gerceklestirir.
/// </summary>
public sealed class TenantService : ITenantService
{
    private readonly AppDbContext _db;

    /// <summary>Servisi olusturur.</summary>
    public TenantService(AppDbContext db)
    {
        _db = db;
    }

    /// <inheritdoc />
    public async Task<Tenant?> GetBySubdomainAsync(string subdomain, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(subdomain)) return null;
        var normalized = subdomain.Trim().ToLowerInvariant();
        return await _db.Tenants
            .AsNoTracking()
            .FirstOrDefaultAsync(t => t.Subdomain == normalized, ct);
    }

    /// <inheritdoc />
    public async Task<bool> SubdomainExistsAsync(string subdomain, CancellationToken ct = default)
    {
        var normalized = (subdomain ?? string.Empty).Trim().ToLowerInvariant();
        return await _db.Tenants.AnyAsync(t => t.Subdomain == normalized, ct);
    }

    /// <inheritdoc />
    public async Task<Result<Tenant>> CreateTenantAsync(string name, string subdomain, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(name))
            return Result.Failure<Tenant>(Error.Validation("Salon adi bos olamaz."));

        var normalized = (subdomain ?? string.Empty).Trim().ToLowerInvariant();
        if (!IsValidSubdomain(normalized))
            return Result.Failure<Tenant>(Error.Validation("Alt alan adi yalniz kucuk harf, rakam ve tire icerebilir (3-40 karakter)."));

        if (await _db.Tenants.AnyAsync(t => t.Subdomain == normalized, ct))
            return Result.Failure<Tenant>(Error.Conflict("Bu alt alan adi zaten kullanimda."));

        var schemaName = BuildSchemaName(normalized);

        var tenant = new Tenant
        {
            Id = Guid.NewGuid(),
            Name = name.Trim(),
            Subdomain = normalized,
            SchemaName = schemaName,
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };

        _db.Tenants.Add(tenant);
        await _db.SaveChangesAsync(ct);

        // PostgreSQL icerisinde tenant icin ayri sema olustur.
        // Sema adi BuildSchemaName ile yalniz harf/rakam/alt cizgi iceriyor; enjeksiyon riski yoktur.
        var safeSchema = schemaName.Replace("\"", string.Empty);
#pragma warning disable EF1002
        await _db.Database.ExecuteSqlRawAsync($"CREATE SCHEMA IF NOT EXISTS \"{safeSchema}\";", ct);
#pragma warning restore EF1002

        return Result.Success(tenant);
    }

    private static bool IsValidSubdomain(string value)
    {
        if (string.IsNullOrWhiteSpace(value)) return false;
        if (value.Length is < 3 or > 40) return false;
        foreach (var ch in value)
        {
            if (!(char.IsLower(ch) || char.IsDigit(ch) || ch == '-')) return false;
        }
        return value[0] != '-' && value[^1] != '-';
    }

    private static string BuildSchemaName(string subdomain)
    {
        // PostgreSQL sema adi 63 karakter ile sinirlidir; tenant_ onekiyle olusturulur.
        var sanitized = subdomain.Replace('-', '_');
        var schema = $"tenant_{sanitized}";
        return schema.Length > 63 ? schema[..63] : schema;
    }
}
