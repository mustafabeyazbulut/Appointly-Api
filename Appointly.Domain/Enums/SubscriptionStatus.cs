namespace Appointly.Domain.Enums;

/// <summary>
/// Abonelik durumunu belirten numaralandirma.
/// </summary>
public enum SubscriptionStatus
{
    /// <summary>Abonelik aktif.</summary>
    Active = 1,

    /// <summary>Abonelik iptal edildi.</summary>
    Cancelled = 2,

    /// <summary>Abonelik odeme gecikmesinde.</summary>
    PastDue = 3
}
