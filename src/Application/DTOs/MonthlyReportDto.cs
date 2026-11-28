using AnkaVPS.Domain.Enums;

namespace AnkaVPS.Application.DTOs;

/// <summary>
/// Aylık prim raporu sonuçlarını ve filtreleme kriterlerini taşıyan veri transfer nesnesi.
/// </summary>
public class MonthlyReportDto
{
    public int Year { get; set; }
    public int Month { get; set; }
    public Department? DepartmentFilter { get; set; }
    public IReadOnlyList<EmployeeMonthlySummaryDto> Items { get; set; } = Array.Empty<EmployeeMonthlySummaryDto>();
    public int GrandTotalNetQuantity { get; set; }
    public decimal GrandTotalBonus { get; set; }
}
