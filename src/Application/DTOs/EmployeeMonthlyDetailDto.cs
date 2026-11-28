using AnkaVPS.Domain.Enums;

namespace AnkaVPS.Application.DTOs;

/// <summary>
/// Seçili personelin belirtilen aydaki tüm üretim, prim ve gün gün detaylarını içeren veri transfer nesnesi.
/// </summary>
public class EmployeeMonthlyDetailDto
{
    public int EmployeeId { get; set; }
    public string SicilNo { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public Department Department { get; set; }
    public DateOnly HireDate { get; set; }
    public int Year { get; set; }
    public int Month { get; set; }

    public int TotalNetQuantity { get; set; }
    public decimal TotalBonus { get; set; }

    public List<DailyBonusDetailDto> DailyDetails { get; set; } = new();
}
