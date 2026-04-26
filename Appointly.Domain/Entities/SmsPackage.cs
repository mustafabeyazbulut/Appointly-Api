namespace Appointly.Domain.Entities;

/// <summary>
/// Satin alinabilen SMS paketini temsil eder.
/// </summary>
public class SmsPackage
{
    /// <summary>Benzersiz SMS paket kimligi.</summary>
    public Guid Id { get; set; }

    /// <summary>Paketteki SMS adedi.</summary>
    public int SmsCount { get; set; }

    /// <summary>Paketin fiyati (TRY).</summary>
    public decimal Price { get; set; }

    /// <summary>Paket aktif mi? (Satin alinabilir mi?)</summary>
    public bool IsActive { get; set; }

    /// <summary>Son guncelleme zamani (UTC).</summary>
    public DateTime UpdatedAt { get; set; }
}
