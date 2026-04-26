namespace Appointly.Shared.Results;

/// <summary>
/// Hata bilgilerini temsil eder. Kod ve aciklama tasir.
/// </summary>
public sealed record Error(string Code, string Description)
{
    /// <summary>Hata yok durumunu ifade eden ozel deger.</summary>
    public static readonly Error None = new(string.Empty, string.Empty);

    /// <summary>Null deger hatasi.</summary>
    public static readonly Error NullValue = new("Error.NullValue", "Null deger gecerli degil.");

    /// <summary>Dogrulama hatasi olustur.</summary>
    public static Error Validation(string description) => new("Validation", description);

    /// <summary>Bulunamadi hatasi olustur.</summary>
    public static Error NotFound(string description) => new("NotFound", description);

    /// <summary>Catisma (conflict) hatasi olustur.</summary>
    public static Error Conflict(string description) => new("Conflict", description);

    /// <summary>Yetkisiz erisim hatasi olustur.</summary>
    public static Error Unauthorized(string description) => new("Unauthorized", description);

    /// <summary>Sunucu tarafinda beklenmeyen hata olustur.</summary>
    public static Error Failure(string description) => new("Failure", description);
}
