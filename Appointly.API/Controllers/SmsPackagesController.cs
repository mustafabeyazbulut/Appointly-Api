using Appointly.Application.Abstractions.SmsPackages;
using Microsoft.AspNetCore.Mvc;

namespace Appointly.API.Controllers;

/// <summary>
/// Public SMS paket listesi endpoint'leri.
/// </summary>
[ApiController]
[Route("api/sms-packages")]
public class SmsPackagesController : ControllerBase
{
    private readonly ISmsPackageService _smsPackageService;

    /// <summary>Controller'i olusturur.</summary>
    public SmsPackagesController(ISmsPackageService smsPackageService)
    {
        _smsPackageService = smsPackageService;
    }

    /// <summary>Aktif tum SMS paketlerini dondurur. Kimlik dogrulama gerekmez.</summary>
    [HttpGet]
    public async Task<IActionResult> GetActive(CancellationToken ct)
    {
        var items = await _smsPackageService.GetActivePackagesAsync(ct);
        return Ok(items);
    }
}
