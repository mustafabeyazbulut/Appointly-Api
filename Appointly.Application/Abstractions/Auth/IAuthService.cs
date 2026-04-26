using Appointly.Application.DTOs.Auth;
using Appointly.Shared.Results;

namespace Appointly.Application.Abstractions.Auth;

/// <summary>
/// Kimlik dogrulama islerini tanimlar: tenant kayit, giris ve token yenileme.
/// </summary>
public interface IAuthService
{
    /// <summary>Yeni tenant ve ilk admin kullaniciyi olusturur; token dondurur.</summary>
    Task<Result<AuthTokenResponse>> RegisterTenantAsync(RegisterTenantRequest request, CancellationToken ct = default);

    /// <summary>Kullanici girisini yapar, tokenlari dondurur.</summary>
    Task<Result<AuthTokenResponse>> LoginAsync(LoginRequest request, CancellationToken ct = default);

    /// <summary>Refresh token ile yeni bir access token uretir.</summary>
    Task<Result<AuthTokenResponse>> RefreshTokenAsync(RefreshTokenRequest request, CancellationToken ct = default);
}
