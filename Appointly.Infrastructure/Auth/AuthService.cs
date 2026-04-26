using Appointly.Application.Abstractions.Auth;
using Appointly.Application.Abstractions.Tenancy;
using Appointly.Application.DTOs.Auth;
using Appointly.Domain.Entities;
using Appointly.Domain.Enums;
using Appointly.Infrastructure.Persistence;
using Appointly.Shared.Results;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace Appointly.Infrastructure.Auth;

/// <summary>
/// Kimlik dogrulama islemlerini (kayit, giris, token yenileme) gerceklestirir.
/// </summary>
public sealed class AuthService : IAuthService
{
    private readonly AppDbContext _db;
    private readonly UserManager<AppUser> _userManager;
    private readonly RoleManager<IdentityRole<Guid>> _roleManager;
    private readonly ITenantService _tenantService;
    private readonly IJwtTokenService _jwt;
    private readonly JwtOptions _jwtOptions;

    /// <summary>Servisi olusturur.</summary>
    public AuthService(
        AppDbContext db,
        UserManager<AppUser> userManager,
        RoleManager<IdentityRole<Guid>> roleManager,
        ITenantService tenantService,
        IJwtTokenService jwt,
        IOptions<JwtOptions> jwtOptions)
    {
        _db = db;
        _userManager = userManager;
        _roleManager = roleManager;
        _tenantService = tenantService;
        _jwt = jwt;
        _jwtOptions = jwtOptions.Value;
    }

    /// <inheritdoc />
    public async Task<Result<AuthTokenResponse>> RegisterTenantAsync(RegisterTenantRequest request, CancellationToken ct = default)
    {
        if (request is null) return Result.Failure<AuthTokenResponse>(Error.Validation("Istek govdesi bos olamaz."));
        if (string.IsNullOrWhiteSpace(request.AdminEmail))
            return Result.Failure<AuthTokenResponse>(Error.Validation("E-posta zorunludur."));
        if (string.IsNullOrWhiteSpace(request.AdminPassword))
            return Result.Failure<AuthTokenResponse>(Error.Validation("Sifre zorunludur."));

        // Ayni e-posta ile kullanici var mi?
        var existing = await _userManager.FindByEmailAsync(request.AdminEmail);
        if (existing is not null)
            return Result.Failure<AuthTokenResponse>(Error.Conflict("Bu e-posta zaten kayitli."));

        // Tenant ve semayi olustur.
        var tenantResult = await _tenantService.CreateTenantAsync(request.TenantName, request.Subdomain, ct);
        if (tenantResult.IsFailure)
            return Result.Failure<AuthTokenResponse>(tenantResult.Error);

        var tenant = tenantResult.Value;

        // Starter plan'i bul ve bu tenant icin abonelik olustur.
        var starter = await _db.Plans.FirstOrDefaultAsync(p => p.Name == "Starter", ct);
        if (starter is not null)
        {
            _db.Subscriptions.Add(new Subscription
            {
                Id = Guid.NewGuid(),
                TenantId = tenant.Id,
                PlanId = starter.Id,
                StartDate = DateTime.UtcNow,
                EndDate = null,
                Status = SubscriptionStatus.Active,
                StripeSubscriptionId = null
            });
            await _db.SaveChangesAsync(ct);
        }

        // Admin kullaniciyi olustur.
        var user = new AppUser
        {
            Id = Guid.NewGuid(),
            UserName = request.AdminEmail,
            Email = request.AdminEmail,
            EmailConfirmed = true,
            FullName = request.AdminFullName,
            TenantId = tenant.Id
        };

        var createResult = await _userManager.CreateAsync(user, request.AdminPassword);
        if (!createResult.Succeeded)
        {
            var msg = string.Join("; ", createResult.Errors.Select(e => e.Description));
            return Result.Failure<AuthTokenResponse>(Error.Validation(msg));
        }

        if (!await _roleManager.RoleExistsAsync(AppRoles.TenantAdmin))
        {
            await _roleManager.CreateAsync(new IdentityRole<Guid>(AppRoles.TenantAdmin));
        }
        await _userManager.AddToRoleAsync(user, AppRoles.TenantAdmin);

        return await IssueTokensAsync(user, ct);
    }

    /// <inheritdoc />
    public async Task<Result<AuthTokenResponse>> LoginAsync(LoginRequest request, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(request.Email) || string.IsNullOrWhiteSpace(request.Password))
            return Result.Failure<AuthTokenResponse>(Error.Validation("E-posta ve sifre zorunludur."));

        var user = await _userManager.FindByEmailAsync(request.Email);
        if (user is null)
            return Result.Failure<AuthTokenResponse>(Error.Unauthorized("E-posta ya da sifre hatali."));

        var passwordOk = await _userManager.CheckPasswordAsync(user, request.Password);
        if (!passwordOk)
            return Result.Failure<AuthTokenResponse>(Error.Unauthorized("E-posta ya da sifre hatali."));

        return await IssueTokensAsync(user, ct);
    }

    /// <inheritdoc />
    public async Task<Result<AuthTokenResponse>> RefreshTokenAsync(RefreshTokenRequest request, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(request.AccessToken) || string.IsNullOrWhiteSpace(request.RefreshToken))
            return Result.Failure<AuthTokenResponse>(Error.Validation("AccessToken ve RefreshToken zorunludur."));

        var principal = _jwt.GetPrincipalFromExpiredToken(request.AccessToken);
        var sub = principal?.FindFirst(System.IdentityModel.Tokens.Jwt.JwtRegisteredClaimNames.Sub)?.Value
                  ?? principal?.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
        if (sub is null || !Guid.TryParse(sub, out var userId))
            return Result.Failure<AuthTokenResponse>(Error.Unauthorized("Gecersiz token."));

        var user = await _userManager.FindByIdAsync(userId.ToString());
        if (user is null ||
            user.RefreshToken != request.RefreshToken ||
            user.RefreshTokenExpiresAt is null ||
            user.RefreshTokenExpiresAt <= DateTime.UtcNow)
        {
            return Result.Failure<AuthTokenResponse>(Error.Unauthorized("Refresh token gecersiz ya da suresi dolmus."));
        }

        return await IssueTokensAsync(user, ct);
    }

    private async Task<Result<AuthTokenResponse>> IssueTokensAsync(AppUser user, CancellationToken ct)
    {
        var roles = await _userManager.GetRolesAsync(user);
        var access = _jwt.GenerateAccessToken(user, roles);
        var refresh = _jwt.GenerateRefreshToken();

        user.RefreshToken = refresh;
        user.RefreshTokenExpiresAt = DateTime.UtcNow.AddDays(_jwtOptions.RefreshTokenDays);
        await _userManager.UpdateAsync(user);

        string? subdomain = null;
        if (user.TenantId.HasValue)
        {
            var tenant = await _db.Tenants.AsNoTracking().FirstOrDefaultAsync(t => t.Id == user.TenantId, ct);
            subdomain = tenant?.Subdomain;
        }

        var response = new AuthTokenResponse(
            access,
            refresh,
            DateTime.UtcNow.AddMinutes(_jwtOptions.AccessTokenMinutes),
            user.TenantId,
            subdomain);

        return Result.Success(response);
    }
}
