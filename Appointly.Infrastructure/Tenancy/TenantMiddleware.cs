using Appointly.Application.Abstractions.Tenancy;
using Microsoft.AspNetCore.Http;

namespace Appointly.Infrastructure.Tenancy;

/// <summary>
/// Her HTTP istegi icin Host header'indan tenant'i cozumler ve ITenantContext'i doldurur.
/// Ornek: "salonname.appointly.com" icin "salonname" alt alan adi kullanilir.
/// </summary>
public sealed class TenantMiddleware
{
    private readonly RequestDelegate _next;

    /// <summary>Middleware'i olusturur.</summary>
    public TenantMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    /// <summary>Tenant cozumleme islemini yapar.</summary>
    public async Task InvokeAsync(HttpContext context, ITenantContext tenantContext, ITenantService tenantService)
    {
        var host = context.Request.Host.Host;
        var subdomain = ExtractSubdomain(host);
        if (!string.IsNullOrEmpty(subdomain))
        {
            var tenant = await tenantService.GetBySubdomainAsync(subdomain, context.RequestAborted);
            if (tenant is not null && tenant.IsActive)
            {
                tenantContext.SetTenant(tenant.Id, tenant.SchemaName, tenant.Subdomain);
            }
        }

        await _next(context);
    }

    private static string? ExtractSubdomain(string host)
    {
        if (string.IsNullOrWhiteSpace(host)) return null;

        // localhost veya IP adresleri icin tenant cozumlenmez.
        if (host.Equals("localhost", StringComparison.OrdinalIgnoreCase)) return null;
        if (System.Net.IPAddress.TryParse(host, out _)) return null;

        var parts = host.Split('.');
        // ornek: salonname.appointly.com -> 3 parca
        if (parts.Length < 3) return null;

        var candidate = parts[0].ToLowerInvariant();
        // "www" alt alan adi tenant olarak kabul edilmez.
        if (candidate is "www" or "api") return null;

        return candidate;
    }
}
