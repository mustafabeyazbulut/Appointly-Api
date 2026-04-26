namespace Appointly.Application.DTOs.Auth;

/// <summary>
/// Yeni tenant kaydi istegi govdesi.
/// </summary>
/// <param name="TenantName">Salon adi.</param>
/// <param name="Subdomain">Benzersiz alt alan adi (ornek: salonname).</param>
/// <param name="AdminFullName">Yonetici tam adi.</param>
/// <param name="AdminEmail">Yonetici e-posta adresi.</param>
/// <param name="AdminPassword">Yonetici sifresi.</param>
public sealed record RegisterTenantRequest(
    string TenantName,
    string Subdomain,
    string AdminFullName,
    string AdminEmail,
    string AdminPassword);
