namespace Appointly.Domain.Enums;

/// <summary>
/// Uygulama icindeki Identity rollerinin sabit adlari.
/// </summary>
public static class AppRoles
{
    /// <summary>Platform sahibi, tum admin endpoint'lerine erisir.</summary>
    public const string SuperAdmin = "SuperAdmin";

    /// <summary>Salon sahibi, kendi salonunu yonetir.</summary>
    public const string TenantAdmin = "TenantAdmin";

    /// <summary>Salon calisani, sinirli erisime sahiptir.</summary>
    public const string Staff = "Staff";

    /// <summary>Tum rollerin listesi.</summary>
    public static IReadOnlyList<string> All => new[] { SuperAdmin, TenantAdmin, Staff };
}
