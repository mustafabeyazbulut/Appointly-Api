using Appointly.Domain.Enums;

namespace Appointly.Domain.Entities;

/// <summary>
/// Bir tenant'in bir plana aboneligini temsil eder.
/// </summary>
public class Subscription
{
    /// <summary>Benzersiz abonelik kimligi.</summary>
    public Guid Id { get; set; }

    /// <summary>Aboneligin ait oldugu tenant kimligi.</summary>
    public Guid TenantId { get; set; }

    /// <summary>Abone olunan planin kimligi.</summary>
    public Guid PlanId { get; set; }

    /// <summary>Abonelik baslangic tarihi (UTC).</summary>
    public DateTime StartDate { get; set; }

    /// <summary>Abonelik bitis tarihi (UTC). Belirsiz ise null.</summary>
    public DateTime? EndDate { get; set; }

    /// <summary>Abonelik durumu.</summary>
    public SubscriptionStatus Status { get; set; }

    /// <summary>Stripe sistemindeki abonelik kimligi. Ucretsiz planlar icin bos olabilir.</summary>
    public string? StripeSubscriptionId { get; set; }
}
