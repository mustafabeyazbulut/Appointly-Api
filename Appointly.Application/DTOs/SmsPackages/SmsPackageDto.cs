namespace Appointly.Application.DTOs.SmsPackages;

/// <summary>
/// SMS paketi istemciye donen temsili.
/// </summary>
public sealed record SmsPackageDto(
    Guid Id,
    int SmsCount,
    decimal Price,
    bool IsActive,
    DateTime UpdatedAt);
