using Appointly.API.Extensions;
using Appointly.Application.Abstractions.SmsPackages;
using Appointly.Application.DTOs.SmsPackages;
using Appointly.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Appointly.API.Controllers.Admin;

/// <summary>
/// Platform yoneticisine (SuperAdmin) ozel SMS paket yonetim endpoint'leri.
/// </summary>
[ApiController]
[Route("api/admin/sms-packages")]
[Authorize(Roles = AppRoles.SuperAdmin)]
public class AdminSmsPackagesController : ControllerBase
{
    private readonly ISmsPackageService _smsPackageService;

    /// <summary>Controller'i olusturur.</summary>
    public AdminSmsPackagesController(ISmsPackageService smsPackageService)
    {
        _smsPackageService = smsPackageService;
    }

    /// <summary>Pasifler dahil tum SMS paketlerini dondurur.</summary>
    [HttpGet]
    public async Task<IActionResult> GetAll(CancellationToken ct)
    {
        var items = await _smsPackageService.GetAllPackagesAsync(ct);
        return Ok(items);
    }

    /// <summary>SMS paketini gunceller.</summary>
    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateSmsPackageRequest request, CancellationToken ct)
        => (await _smsPackageService.UpdatePackageAsync(id, request, ct)).ToActionResult();

    /// <summary>SMS paketini aktif/pasif duruma getirir.</summary>
    [HttpPost("{id:guid}/toggle")]
    public async Task<IActionResult> Toggle(Guid id, CancellationToken ct)
        => (await _smsPackageService.TogglePackageAsync(id, ct)).ToActionResult();
}
