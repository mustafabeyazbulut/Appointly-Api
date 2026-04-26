namespace Appointly.Domain.Entities;

/// <summary>
/// Abonelik paketini (plan) temsil eder.
/// Ornekler: Starter (ucretsiz), Professional (aylik ucretli).
/// </summary>
public class Plan
{
    /// <summary>Benzersiz plan kimligi.</summary>
    public Guid Id { get; set; }

    /// <summary>Plan adi (Starter, Professional vb.).</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Aylik fiyat (TRY).</summary>
    public decimal MonthlyPrice { get; set; }

    /// <summary>Maksimum calisan sayisi. -1 sinirsiz.</summary>
    public int MaxEmployees { get; set; }

    /// <summary>Aylik maksimum randevu sayisi. -1 sinirsiz.</summary>
    public int MaxAppointmentsPerMonth { get; set; }

    /// <summary>SMS ozelligine erisim hakki var mi?</summary>
    public bool HasSmsAccess { get; set; }

    /// <summary>Ozel SMS sablonu olusturabilir mi?</summary>
    public bool HasCustomSmsTemplates { get; set; }

    /// <summary>Rapor ekranlarina erisimi var mi?</summary>
    public bool HasReports { get; set; }

    /// <summary>Plan aktif mi? (Musteriler tarafindan satin alinabilir mi?)</summary>
    public bool IsActive { get; set; }

    /// <summary>Son guncelleme zamani (UTC).</summary>
    public DateTime UpdatedAt { get; set; }
}
