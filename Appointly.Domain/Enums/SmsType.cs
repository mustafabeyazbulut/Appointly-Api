namespace Appointly.Domain.Enums;

/// <summary>
/// SMS gonderim turunu belirten numaralandirma.
/// </summary>
public enum SmsType
{
    /// <summary>Randevu hatirlatma SMS'i.</summary>
    Reminder = 1,

    /// <summary>Randevu onay SMS'i.</summary>
    Confirmation = 2,

    /// <summary>Ozel (custom) SMS.</summary>
    Custom = 3
}
