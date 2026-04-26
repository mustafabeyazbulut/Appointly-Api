using Appointly.Domain.Enums;

namespace Appointly.Domain.Entities;

/// <summary>
/// Gonderilen bir SMS'in kullanim kaydini temsil eder.
/// </summary>
public class SmsUsage
{
    /// <summary>Benzersiz SMS kullanim kaydi kimligi.</summary>
    public Guid Id { get; set; }

    /// <summary>Kaydin ait oldugu tenant kimligi.</summary>
    public Guid TenantId { get; set; }

    /// <summary>SMS gonderilen telefon numarasi.</summary>
    public string PhoneNumber { get; set; } = string.Empty;

    /// <summary>Gonderim zamani (UTC).</summary>
    public DateTime SentAt { get; set; }

    /// <summary>SMS turu.</summary>
    public SmsType Type { get; set; }

    /// <summary>Gonderim basarili mi?</summary>
    public bool IsSuccess { get; set; }

    /// <summary>SMS'in hangi kontor kaynagindan dusuldugu.</summary>
    public SmsCreditSource CreditSource { get; set; }
}
