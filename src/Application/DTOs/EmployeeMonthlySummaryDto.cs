using AnkaVPS.Domain.Enums;

namespace AnkaVPS.Application.DTOs;

/// <summary>
/// Aylık prim raporunda tek bir personelin aylık toplam verilerini temsil eden veri transfer nesnesi.
/// </summary>
public class EmployeeMonthlySummaryDto
{
    public int EmployeeId { get; set; }
    public string SicilNo { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public Department Department { get; set; }
    public int TotalNetQuantity { get; set; }
    public decimal TotalBonus { get; set; }
}
