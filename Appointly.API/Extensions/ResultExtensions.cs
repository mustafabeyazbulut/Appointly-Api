using Appointly.Shared.Results;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Appointly.API.Extensions;

/// <summary>
/// Result nesnelerini ASP.NET Core IActionResult'larina donusturen yardimci metotlar.
/// </summary>
public static class ResultExtensions
{
    /// <summary>Result'u uygun HTTP cevabina donusturur.</summary>
    public static IActionResult ToActionResult(this Result result)
    {
        if (result.IsSuccess) return new OkResult();
        return MapError(result.Error);
    }

    /// <summary>Degerli Result'u uygun HTTP cevabina donusturur.</summary>
    public static IActionResult ToActionResult<TValue>(this Result<TValue> result)
    {
        if (result.IsSuccess) return new OkObjectResult(result.Value);
        return MapError(result.Error);
    }

    private static IActionResult MapError(Error error)
    {
        var payload = new { error = error.Code, message = error.Description };
        return error.Code switch
        {
            "Validation" => new BadRequestObjectResult(payload),
            "NotFound" => new NotFoundObjectResult(payload),
            "Conflict" => new ConflictObjectResult(payload),
            "Unauthorized" => new ObjectResult(payload) { StatusCode = StatusCodes.Status401Unauthorized },
            _ => new ObjectResult(payload) { StatusCode = StatusCodes.Status500InternalServerError }
        };
    }
}
