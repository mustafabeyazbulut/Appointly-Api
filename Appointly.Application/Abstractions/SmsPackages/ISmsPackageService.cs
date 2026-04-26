using Appointly.Application.DTOs.SmsPackages;
using Appointly.Shared.Results;

namespace Appointly.Application.Abstractions.SmsPackages;

/// <summary>
/// SMS paketi yonetimi ile ilgili public ve admin servis islerini tanimlar.
/// </summary>
public interface ISmsPackageService
{
    /// <summary>Musterilere gosterilecek aktif SMS paketlerini getirir.</summary>
    Task<IReadOnlyList<SmsPackageDto>> GetActivePackagesAsync(CancellationToken ct = default);

    /// <summary>Pasif dahil tum SMS paketlerini getirir (admin).</summary>
    Task<IReadOnlyList<SmsPackageDto>> GetAllPackagesAsync(CancellationToken ct = default);

    /// <summary>SMS paketi guncelleme islemi (admin).</summary>
    Task<Result<SmsPackageDto>> UpdatePackageAsync(Guid id, UpdateSmsPackageRequest request, CancellationToken ct = default);

    /// <summary>SMS paketini aktif/pasif duruma alir (admin).</summary>
    Task<Result<SmsPackageDto>> TogglePackageAsync(Guid id, CancellationToken ct = default);
}
