namespace Appointly.Application.DTOs.Auth;

/// <summary>
/// Token yenileme istegi govdesi.
/// </summary>
/// <param name="AccessToken">Mevcut (suresi dolmus olabilir) access token.</param>
/// <param name="RefreshToken">Gecerli refresh token.</param>
public sealed record RefreshTokenRequest(string AccessToken, string RefreshToken);
