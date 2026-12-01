using AnkaVPS.Domain.Enums;

namespace AnkaVPS.Application.DTOs;

/// <summary>
/// Mevcut günlük üretim kaydını güncelleme isteğini taşır.
/// </summary>
public class UpdateProductionRecordDto
{
    public int Id { get; set; }
    public int EmployeeId { get; set; }
    public DateOnly Date { get; set; }
    public Shift Shift { get; set; }
    public int ProducedQuantity { get; set; }
    public int DefectiveQuantity { get; set; }
}
