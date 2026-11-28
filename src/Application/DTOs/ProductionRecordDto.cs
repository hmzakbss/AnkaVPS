using AnkaVPS.Domain.Enums;

namespace AnkaVPS.Application.DTOs;

/// <summary>
/// Günlük üretim kaydının listeleme ve görüntüleme DTO modeli.
/// </summary>
public class ProductionRecordDto
{
    public int Id { get; set; }
    public int EmployeeId { get; set; }
    public string EmployeeName { get; set; } = string.Empty;
    public string SicilNo { get; set; } = string.Empty;
    public Department Department { get; set; }
    public DateOnly Date { get; set; }
    public Shift Shift { get; set; }
    public int ProducedQuantity { get; set; }
    public int DefectiveQuantity { get; set; }
    public int NetQuantity => ProducedQuantity - DefectiveQuantity;
    public decimal DefectRate => ProducedQuantity > 0 
        ? Math.Round((decimal)DefectiveQuantity / ProducedQuantity * 100m, 2, MidpointRounding.AwayFromZero) 
        : 0m;
}
