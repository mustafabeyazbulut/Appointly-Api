using Appointly.Application.Abstractions.Plans;
using Appointly.Application.DTOs.Plans;
using Appointly.Infrastructure.Persistence;
using Appointly.Shared.Results;
using Microsoft.EntityFrameworkCore;

namespace Appointly.Infrastructure.Services;

/// <summary>
/// Plan listeleme ve yonetim islemlerini gerceklestirir.
/// </summary>
public sealed class PlanService : IPlanService
{
    private readonly AppDbContext _db;

    /// <summary>Servisi olusturur.</summary>
    public PlanService(AppDbContext db)
    {
        _db = db;
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<PlanDto>> GetActivePlansAsync(CancellationToken ct = default)
    {
        return await _db.Plans
            .AsNoTracking()
            .Where(p => p.IsActive)
            .OrderBy(p => p.MonthlyPrice)
            .Select(p => new PlanDto(
                p.Id, p.Name, p.MonthlyPrice, p.MaxEmployees, p.MaxAppointmentsPerMonth,
                p.HasSmsAccess, p.HasCustomSmsTemplates, p.HasReports, p.IsActive, p.UpdatedAt))
            .ToListAsync(ct);
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<PlanDto>> GetAllPlansAsync(CancellationToken ct = default)
    {
        return await _db.Plans
            .AsNoTracking()
            .OrderBy(p => p.MonthlyPrice)
            .Select(p => new PlanDto(
                p.Id, p.Name, p.MonthlyPrice, p.MaxEmployees, p.MaxAppointmentsPerMonth,
                p.HasSmsAccess, p.HasCustomSmsTemplates, p.HasReports, p.IsActive, p.UpdatedAt))
            .ToListAsync(ct);
    }

    /// <inheritdoc />
    public async Task<Result<PlanDto>> UpdatePlanAsync(Guid id, UpdatePlanRequest request, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(request.Name))
            return Result.Failure<PlanDto>(Error.Validation("Plan adi zorunludur."));
        if (request.MonthlyPrice < 0)
            return Result.Failure<PlanDto>(Error.Validation("Aylik fiyat negatif olamaz."));

        var plan = await _db.Plans.FirstOrDefaultAsync(p => p.Id == id, ct);
        if (plan is null)
            return Result.Failure<PlanDto>(Error.NotFound("Plan bulunamadi."));

        plan.Name = request.Name.Trim();
        plan.MonthlyPrice = request.MonthlyPrice;
        plan.MaxEmployees = request.MaxEmployees;
        plan.MaxAppointmentsPerMonth = request.MaxAppointmentsPerMonth;
        plan.HasSmsAccess = request.HasSmsAccess;
        plan.HasCustomSmsTemplates = request.HasCustomSmsTemplates;
        plan.HasReports = request.HasReports;
        plan.UpdatedAt = DateTime.UtcNow;

        await _db.SaveChangesAsync(ct);
        return Result.Success(ToDto(plan));
    }

    /// <inheritdoc />
    public async Task<Result<PlanDto>> TogglePlanAsync(Guid id, CancellationToken ct = default)
    {
        var plan = await _db.Plans.FirstOrDefaultAsync(p => p.Id == id, ct);
        if (plan is null)
            return Result.Failure<PlanDto>(Error.NotFound("Plan bulunamadi."));

        plan.IsActive = !plan.IsActive;
        plan.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync(ct);

        return Result.Success(ToDto(plan));
    }

    private static PlanDto ToDto(Domain.Entities.Plan p) => new(
        p.Id, p.Name, p.MonthlyPrice, p.MaxEmployees, p.MaxAppointmentsPerMonth,
        p.HasSmsAccess, p.HasCustomSmsTemplates, p.HasReports, p.IsActive, p.UpdatedAt);
}
