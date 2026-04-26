namespace Appointly.Application.DTOs.Auth;

/// <summary>
/// Kimlik dogrulama cevabi: access ve refresh token ile kullanici bilgileri.
/// </summary>
/// <param name="AccessToken">Imzali JWT access token.</param>
/// <param name="RefreshToken">Refresh token.</param>
/// <param name="ExpiresAt">Access token gecerlilik bitis zamani (UTC).</param>
/// <param name="TenantId">Baglanilan tenant kimligi. SuperAdmin icin null.</param>
/// <param name="Subdomain">Tenant alt alan adi.</param>
public sealed record AuthTokenResponse(
    string AccessToken,
    string RefreshToken,
    DateTime ExpiresAt,
    Guid? TenantId,
    string? Subdomain);
