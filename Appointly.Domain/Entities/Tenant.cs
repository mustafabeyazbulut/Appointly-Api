namespace Appointly.Domain.Entities;

/// <summary>
/// Platformdaki salon (tenant) kaydini temsil eder.
/// Her tenant icin ayri bir PostgreSQL sema'si olusturulur.
/// </summary>
public class Tenant
{
    /// <summary>Benzersiz tenant tanimlayicisi.</summary>
    public Guid Id { get; set; }

    /// <summary>Salon adi.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Tenant'a ait benzersiz alt alan adi (ornek: salonname).</summary>
    public string Subdomain { get; set; } = string.Empty;

    /// <summary>PostgreSQL'de tenant verilerinin bulundugu sema adi.</summary>
    public string SchemaName { get; set; } = string.Empty;

    /// <summary>Tenant aktif mi?</summary>
    public bool IsActive { get; set; }

    /// <summary>Kayit olusturulma zamani (UTC).</summary>
    public DateTime CreatedAt { get; set; }
}
