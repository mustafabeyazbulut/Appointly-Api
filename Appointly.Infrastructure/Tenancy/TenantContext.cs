using Appointly.Application.Abstractions.Tenancy;

namespace Appointly.Infrastructure.Tenancy;

/// <summary>
/// HTTP istegi omrunde tenant bilgilerini tasiyan scoped baglam.
/// TenantMiddleware tarafindan doldurulur.
/// </summary>
public sealed class TenantContext : ITenantContext
{
    /// <inheritdoc />
    public Guid? TenantId { get; private set; }

    /// <inheritdoc />
    public string? SchemaName { get; private set; }

    /// <inheritdoc />
    public string? Subdomain { get; private set; }

    /// <inheritdoc />
    public bool HasTenant => TenantId.HasValue && !string.IsNullOrEmpty(SchemaName);

    /// <inheritdoc />
    public void SetTenant(Guid tenantId, string schemaName, string subdomain)
    {
        TenantId = tenantId;
        SchemaName = schemaName;
        Subdomain = subdomain;
    }
}
