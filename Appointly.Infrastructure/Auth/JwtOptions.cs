namespace Appointly.Infrastructure.Auth;

/// <summary>
/// appsettings.json icerisindeki "Jwt" bolumunu temsil eder.
/// </summary>
public sealed class JwtOptions
{
    /// <summary>Yapilandirma bolum adi.</summary>
    public const string SectionName = "Jwt";

    /// <summary>Token imzalama anahtari (HMAC icin).</summary>
    public string SigningKey { get; set; } = string.Empty;

    /// <summary>Token'i ihrac eden (issuer).</summary>
    public string Issuer { get; set; } = string.Empty;

    /// <summary>Token'i kabul edecek audience.</summary>
    public string Audience { get; set; } = string.Empty;

    /// <summary>Access token gecerlilik suresi (dakika).</summary>
    public int AccessTokenMinutes { get; set; } = 60;

    /// <summary>Refresh token gecerlilik suresi (gun).</summary>
    public int RefreshTokenDays { get; set; } = 14;
}
