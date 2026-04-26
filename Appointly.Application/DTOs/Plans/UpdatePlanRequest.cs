namespace Appointly.Application.DTOs.Plans;

/// <summary>
/// Plan guncelleme istegi govdesi.
/// </summary>
public sealed record UpdatePlanRequest(
    string Name,
    decimal MonthlyPrice,
    int MaxEmployees,
    int MaxAppointmentsPerMonth,
    bool HasSmsAccess,
    bool HasCustomSmsTemplates,
    bool HasReports);
