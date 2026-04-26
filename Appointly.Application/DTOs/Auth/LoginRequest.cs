namespace Appointly.Application.DTOs.Auth;

/// <summary>
/// Giris istegi govdesi.
/// </summary>
/// <param name="Email">Kullanici e-posta adresi.</param>
/// <param name="Password">Kullanici sifresi.</param>
public sealed record LoginRequest(string Email, string Password);
