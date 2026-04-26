using Appointly.Application.DTOs.Plans;
using Appointly.Shared.Results;

namespace Appointly.Application.Abstractions.Plans;

/// <summary>
/// Plan yonetimi ile ilgili public ve admin servis islerini tanimlar.
/// </summary>
public interface IPlanService
{
    /// <summary>Musterilere gosterilecek aktif planlari getirir.</summary>
    Task<IReadOnlyList<PlanDto>> GetActivePlansAsync(CancellationToken ct = default);

    /// <summary>Pasif dahil tum planlari getirir (admin).</summary>
    Task<IReadOnlyList<PlanDto>> GetAllPlansAsync(CancellationToken ct = default);

    /// <summary>Plan guncelleme islemi (admin).</summary>
    Task<Result<PlanDto>> UpdatePlanAsync(Guid id, UpdatePlanRequest request, CancellationToken ct = default);

    /// <summary>Plani aktif/pasif duruma alir (admin).</summary>
    Task<Result<PlanDto>> TogglePlanAsync(Guid id, CancellationToken ct = default);
}
