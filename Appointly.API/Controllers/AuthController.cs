using Appointly.API.Extensions;
using Appointly.Application.Abstractions.Auth;
using Appointly.Application.DTOs.Auth;
using Microsoft.AspNetCore.Mvc;

namespace Appointly.API.Controllers;

/// <summary>
/// Kimlik dogrulama (kayit, giris, token yenileme) endpoint'leri.
/// </summary>
[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;

    /// <summary>Controller'i olusturur.</summary>
    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }

    /// <summary>Yeni tenant ve ilk admin kullaniciyi kayit eder.</summary>
    [HttpPost("register-tenant")]
    public async Task<IActionResult> RegisterTenant([FromBody] RegisterTenantRequest request, CancellationToken ct)
        => (await _authService.RegisterTenantAsync(request, ct)).ToActionResult();

    /// <summary>Kullanici girisi yapar; access ve refresh token dondurur.</summary>
    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequest request, CancellationToken ct)
        => (await _authService.LoginAsync(request, ct)).ToActionResult();

    /// <summary>Refresh token ile yeni access token uretir.</summary>
    [HttpPost("refresh-token")]
    public async Task<IActionResult> Refresh([FromBody] RefreshTokenRequest request, CancellationToken ct)
        => (await _authService.RefreshTokenAsync(request, ct)).ToActionResult();
}
