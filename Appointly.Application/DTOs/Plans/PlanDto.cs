namespace Appointly.Application.DTOs.Plans;

/// <summary>
/// Plan verilerinin istemciye donen temsili.
/// </summary>
public sealed record PlanDto(
    Guid Id,
    string Name,
    decimal MonthlyPrice,
    int MaxEmployees,
    int MaxAppointmentsPerMonth,
    bool HasSmsAccess,
    bool HasCustomSmsTemplates,
    bool HasReports,
    bool IsActive,
    DateTime UpdatedAt);
