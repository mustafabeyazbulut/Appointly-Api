namespace Appointly.Application.DTOs.SmsPackages;

/// <summary>
/// SMS paketi guncelleme istegi govdesi.
/// </summary>
public sealed record UpdateSmsPackageRequest(int SmsCount, decimal Price);
