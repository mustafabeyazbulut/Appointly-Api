using Appointly.API.Extensions;
using Appointly.Application.Abstractions.Plans;
using Appointly.Application.DTOs.Plans;
using Appointly.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Appointly.API.Controllers.Admin;

/// <summary>
/// Platform yoneticisine (SuperAdmin) ozel plan yonetim endpoint'leri.
/// </summary>
[ApiController]
[Route("api/admin/plans")]
[Authorize(Roles = AppRoles.SuperAdmin)]
public class AdminPlansController : ControllerBase
{
    private readonly IPlanService _planService;

    /// <summary>Controller'i olusturur.</summary>
    public AdminPlansController(IPlanService planService)
    {
        _planService = planService;
    }

    /// <summary>Pasifler dahil tum planlari dondurur.</summary>
    [HttpGet]
    public async Task<IActionResult> GetAll(CancellationToken ct)
    {
        var plans = await _planService.GetAllPlansAsync(ct);
        return Ok(plans);
    }

    /// <summary>Plan bilgilerini gunceller.</summary>
    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdatePlanRequest request, CancellationToken ct)
        => (await _planService.UpdatePlanAsync(id, request, ct)).ToActionResult();

    /// <summary>Plani aktif/pasif duruma getirir.</summary>
    [HttpPost("{id:guid}/toggle")]
    public async Task<IActionResult> Toggle(Guid id, CancellationToken ct)
        => (await _planService.TogglePlanAsync(id, ct)).ToActionResult();
}
