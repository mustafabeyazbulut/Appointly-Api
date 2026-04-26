namespace Appointly.Domain.Entities;

/// <summary>
/// Tenant'in satin aldigi ek SMS kontorunu temsil eder.
/// </summary>
public class SmsCredit
{
    /// <summary>Benzersiz SMS kontor kaydi kimligi.</summary>
    public Guid Id { get; set; }

    /// <summary>Kontorun ait oldugu tenant kimligi.</summary>
    public Guid TenantId { get; set; }

    /// <summary>Satin alinan SMS miktari.</summary>
    public int Amount { get; set; }

    /// <summary>Kalan kullanilabilir SMS miktari.</summary>
    public int Remaining { get; set; }

    /// <summary>Satin alma tarihi (UTC).</summary>
    public DateTime PurchasedAt { get; set; }

    /// <summary>Stripe odeme kimligi.</summary>
    public string? StripePaymentId { get; set; }
}
