using Appointly.Domain.Entities;
using Appointly.Shared.Results;

namespace Appointly.Application.Abstractions.Tenancy;

/// <summary>
/// Tenant yonetimi isleri: alt alan cozme, yeni tenant ve PostgreSQL semasi olusturma.
/// </summary>
public interface ITenantService
{
    /// <summary>Alt alan adina gore tenant'i getirir.</summary>
    Task<Tenant?> GetBySubdomainAsync(string subdomain, CancellationToken ct = default);

    /// <summary>Alt alan adinin daha once kullanilip kullanilmadigini kontrol eder.</summary>
    Task<bool> SubdomainExistsAsync(string subdomain, CancellationToken ct = default);

    /// <summary>Yeni tenant ve ona ait PostgreSQL semasini olusturur.</summary>
    Task<Result<Tenant>> CreateTenantAsync(string name, string subdomain, CancellationToken ct = default);
}
