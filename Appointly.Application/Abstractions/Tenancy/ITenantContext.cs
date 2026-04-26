namespace Appointly.Application.Abstractions.Tenancy;

/// <summary>
/// Gecerli istek (request) icin cozulmus tenant bilgilerini tasir.
/// Scoped olarak kaydedilir; TenantMiddleware tarafindan doldurulur.
/// </summary>
public interface ITenantContext
{
    /// <summary>Gecerli tenant kimligi. Tenant yoksa null.</summary>
    Guid? TenantId { get; }

    /// <summary>Gecerli tenant sema adi. Tenant yoksa null.</summary>
    string? SchemaName { get; }

    /// <summary>Gecerli tenant'in alt alan adi.</summary>
    string? Subdomain { get; }

    /// <summary>Istek icin gecerli bir tenant cozumlendi mi?</summary>
    bool HasTenant { get; }

    /// <summary>Tenant bilgilerini cozumlendikten sonra ayarlar.</summary>
    void SetTenant(Guid tenantId, string schemaName, string subdomain);
}
