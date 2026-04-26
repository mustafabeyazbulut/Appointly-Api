using Appointly.Domain.Entities;

namespace Appointly.Application.Abstractions.Auth;

/// <summary>
/// JWT access token ve refresh token uretimi ile ilgili islemleri tanimlar.
/// </summary>
public interface IJwtTokenService
{
    /// <summary>Kullanici ve roller icin access token uretir.</summary>
    string GenerateAccessToken(AppUser user, IEnumerable<string> roles);

    /// <summary>Guvenli rastgele refresh token uretir.</summary>
    string GenerateRefreshToken();

    /// <summary>Suresi dolmus bir access token icin ClaimsPrincipal cozumler.</summary>
    System.Security.Claims.ClaimsPrincipal? GetPrincipalFromExpiredToken(string token);
}
