using AnkaVPS.Application.DTOs;

namespace AnkaVPS.Web.Models;

/// <summary>
/// Personel aylık detay ekranı için view model sınıfı.
/// </summary>
public class EmployeeMonthlyDetailViewModel
{
    public EmployeeMonthlyDetailDto Detail { get; set; } = new();

    public string SelectedYearMonth => $"{Detail.Year:D4}-{Detail.Month:D2}";
}
