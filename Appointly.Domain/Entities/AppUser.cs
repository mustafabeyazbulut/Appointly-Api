using Microsoft.AspNetCore.Identity;

namespace Appointly.Domain.Entities;

/// <summary>
/// Identity uzerine genisletilmis uygulama kullanicisi.
/// Her kullanici bir tenant'a bagli olabilir; SuperAdmin icin TenantId null olabilir.
/// </summary>
public class AppUser : IdentityUser<Guid>
{
    /// <summary>Kullanicinin bagli oldugu tenant kimligi. SuperAdmin icin null.</summary>
    public Guid? TenantId { get; set; }

    /// <summary>Kullanicinin tam adi.</summary>
    public string FullName { get; set; } = string.Empty;

    /// <summary>Refresh token degeri.</summary>
    public string? RefreshToken { get; set; }

    /// <summary>Refresh token gecerlilik bitis zamani (UTC).</summary>
    public DateTime? RefreshTokenExpiresAt { get; set; }
}
