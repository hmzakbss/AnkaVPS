using AnkaVPS.Application.DTOs;
using AnkaVPS.Domain.Enums;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace AnkaVPS.Web.Models;

/// <summary>
/// Aylık prim raporu görünümüne filtreleri ve hesaplama sonuçlarını aktaran ViewModel.
/// </summary>
public class MonthlyReportViewModel
{
    public int Year { get; set; }
    public int Month { get; set; }
    public Department? DepartmentFilter { get; set; }

    /// <summary>
    /// HTML ay seçici (input type="month") için YYYY-MM biçimli dize.
    /// </summary>
    public string SelectedYearMonth => $"{Year:D4}-{Month:D2}";

    public IReadOnlyList<EmployeeMonthlySummaryDto> Items { get; set; } = Array.Empty<EmployeeMonthlySummaryDto>();
    public int GrandTotalNetQuantity { get; set; }
    public decimal GrandTotalBonus { get; set; }

    public SelectList DepartmentList { get; set; } = null!;
}
