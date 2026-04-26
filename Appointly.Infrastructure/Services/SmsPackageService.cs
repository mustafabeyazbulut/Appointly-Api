using Appointly.Application.Abstractions.SmsPackages;
using Appointly.Application.DTOs.SmsPackages;
using Appointly.Infrastructure.Persistence;
using Appointly.Shared.Results;
using Microsoft.EntityFrameworkCore;

namespace Appointly.Infrastructure.Services;

/// <summary>
/// SMS paketlerini listeleme ve yonetme islemlerini gerceklestirir.
/// </summary>
public sealed class SmsPackageService : ISmsPackageService
{
    private readonly AppDbContext _db;

    /// <summary>Servisi olusturur.</summary>
    public SmsPackageService(AppDbContext db)
    {
        _db = db;
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<SmsPackageDto>> GetActivePackagesAsync(CancellationToken ct = default)
    {
        return await _db.SmsPackages
            .AsNoTracking()
            .Where(p => p.IsActive)
            .OrderBy(p => p.SmsCount)
            .Select(p => new SmsPackageDto(p.Id, p.SmsCount, p.Price, p.IsActive, p.UpdatedAt))
            .ToListAsync(ct);
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<SmsPackageDto>> GetAllPackagesAsync(CancellationToken ct = default)
    {
        return await _db.SmsPackages
            .AsNoTracking()
            .OrderBy(p => p.SmsCount)
            .Select(p => new SmsPackageDto(p.Id, p.SmsCount, p.Price, p.IsActive, p.UpdatedAt))
            .ToListAsync(ct);
    }

    /// <inheritdoc />
    public async Task<Result<SmsPackageDto>> UpdatePackageAsync(Guid id, UpdateSmsPackageRequest request, CancellationToken ct = default)
    {
        if (request.SmsCount <= 0)
            return Result.Failure<SmsPackageDto>(Error.Validation("SMS adedi sifirdan buyuk olmalidir."));
        if (request.Price < 0)
            return Result.Failure<SmsPackageDto>(Error.Validation("Fiyat negatif olamaz."));

        var package = await _db.SmsPackages.FirstOrDefaultAsync(p => p.Id == id, ct);
        if (package is null)
            return Result.Failure<SmsPackageDto>(Error.NotFound("SMS paketi bulunamadi."));

        package.SmsCount = request.SmsCount;
        package.Price = request.Price;
        package.UpdatedAt = DateTime.UtcNow;

        await _db.SaveChangesAsync(ct);
        return Result.Success(new SmsPackageDto(package.Id, package.SmsCount, package.Price, package.IsActive, package.UpdatedAt));
    }

    /// <inheritdoc />
    public async Task<Result<SmsPackageDto>> TogglePackageAsync(Guid id, CancellationToken ct = default)
    {
        var package = await _db.SmsPackages.FirstOrDefaultAsync(p => p.Id == id, ct);
        if (package is null)
            return Result.Failure<SmsPackageDto>(Error.NotFound("SMS paketi bulunamadi."));

        package.IsActive = !package.IsActive;
        package.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync(ct);

        return Result.Success(new SmsPackageDto(package.Id, package.SmsCount, package.Price, package.IsActive, package.UpdatedAt));
    }
}
