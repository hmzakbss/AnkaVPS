using AnkaVPS.Application.Interfaces;
using AnkaVPS.Domain.Enums;
using AnkaVPS.Web.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace AnkaVPS.Web.Controllers;

/// <summary>
/// Aylık prim raporu görüntüleme ve bölüm filtreleme isteklerini yöneten denetleyici.
/// </summary>
public class ReportController : Controller
{
    private readonly IReportService _reportService;

    public ReportController(IReportService reportService)
    {
        _reportService = reportService;
    }

    /// <summary>
    /// Aylık prim raporunu görüntüler. Ay seçilmemişse güncel ayı varsayılan olarak kullanır.
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> Index(string? monthYear, Department? departmentFilter, CancellationToken cancellationToken)
    {
        int year;
        int month;

        // "YYYY-MM" formatı çözümlenir (örn: "2026-11")
        if (!string.IsNullOrWhiteSpace(monthYear) && monthYear.Length == 7 && monthYear.Contains('-'))
        {
            var parts = monthYear.Split('-');
            if (!int.TryParse(parts[0], out year) || !int.TryParse(parts[1], out month) || month < 1 || month > 12)
            {
                year = DateTime.Today.Year;
                month = DateTime.Today.Month;
            }
        }
        else
        {
            year = DateTime.Today.Year;
            month = DateTime.Today.Month;
        }

        var reportDto = await _reportService.GetMonthlyReportAsync(year, month, departmentFilter, cancellationToken);

        var viewModel = new MonthlyReportViewModel
        {
            Year = reportDto.Year,
            Month = reportDto.Month,
            DepartmentFilter = reportDto.DepartmentFilter,
            Items = reportDto.Items,
            GrandTotalNetQuantity = reportDto.GrandTotalNetQuantity,
            GrandTotalBonus = reportDto.GrandTotalBonus,
            DepartmentList = GetDepartmentSelectList(reportDto.DepartmentFilter)
        };

        return View(viewModel);
    }

    /// <summary>
    /// Seçili personelin belirtilen ay için gün gün üretim, prim ve neden dökümünü görüntüler.
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> EmployeeDetail(int id, string? monthYear, CancellationToken cancellationToken)
    {
        int year;
        int month;

        if (!string.IsNullOrWhiteSpace(monthYear) && monthYear.Length == 7 && monthYear.Contains('-'))
        {
            var parts = monthYear.Split('-');
            if (!int.TryParse(parts[0], out year) || !int.TryParse(parts[1], out month) || month < 1 || month > 12)
            {
                year = DateTime.Today.Year;
                month = DateTime.Today.Month;
            }
        }
        else
        {
            year = DateTime.Today.Year;
            month = DateTime.Today.Month;
        }

        var detailDto = await _reportService.GetEmployeeMonthlyDetailAsync(id, year, month, cancellationToken);
        if (detailDto == null)
        {
            return NotFound("Personel bulunamadı.");
        }

        var viewModel = new EmployeeMonthlyDetailViewModel
        {
            Detail = detailDto
        };

        return View(viewModel);
    }

    /// <summary>
    /// Aktif ay ve bölüm filtresine göre aylık prim raporunu Excel dosyası olarak indirir.
    /// Controller yalnızca servisi çağırır ve dosyayı döndürür.
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> ExportToExcel(string? monthYear, Department? departmentFilter, CancellationToken cancellationToken)
    {
        int year;
        int month;

        // "YYYY-MM" formatı çözümlenir (örn: "2026-11")
        if (!string.IsNullOrWhiteSpace(monthYear) && monthYear.Length == 7 && monthYear.Contains('-'))
        {
            var parts = monthYear.Split('-');
            if (!int.TryParse(parts[0], out year) || !int.TryParse(parts[1], out month) || month < 1 || month > 12)
            {
                year = DateTime.Today.Year;
                month = DateTime.Today.Month;
            }
        }
        else
        {
            year = DateTime.Today.Year;
            month = DateTime.Today.Month;
        }

        var excelBytes = await _reportService.ExportMonthlyReportToExcelAsync(year, month, departmentFilter, cancellationToken);

        // Dosya adı: PrimRaporu_YYYY-MM.xlsx
        var fileName = $"PrimRaporu_{year:D4}-{month:D2}.xlsx";
        const string contentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";

        return File(excelBytes, contentType, fileName);
    }

    private static SelectList GetDepartmentSelectList(Department? selected)
    {
        var items = new List<SelectListItem>
        {
            new() { Value = "", Text = "Tüm Bölümler" },
            new() { Value = ((int)Department.Kesim).ToString(), Text = "Kesim" },
            new() { Value = ((int)Department.Dikim).ToString(), Text = "Dikim" },
            new() { Value = ((int)Department.Paketleme).ToString(), Text = "Paketleme" }
        };

        return new SelectList(items, "Value", "Text", selected.HasValue ? ((int)selected.Value).ToString() : "");
    }
}
