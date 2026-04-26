using Appointly.Application.Abstractions.Plans;
using Microsoft.AspNetCore.Mvc;

namespace Appointly.API.Controllers;

/// <summary>
/// Public plan listesi endpoint'leri.
/// </summary>
[ApiController]
[Route("api/plans")]
public class PlansController : ControllerBase
{
    private readonly IPlanService _planService;

    /// <summary>Controller'i olusturur.</summary>
    public PlansController(IPlanService planService)
    {
        _planService = planService;
    }

    /// <summary>Aktif tum planlari dondurur. Kimlik dogrulama gerekmez.</summary>
    [HttpGet]
    public async Task<IActionResult> GetActive(CancellationToken ct)
    {
        var plans = await _planService.GetActivePlansAsync(ct);
        return Ok(plans);
    }
}
