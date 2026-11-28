using AnkaVPS.Domain.Enums;

namespace AnkaVPS.Application.DTOs;

/// <summary>
/// Personelin tek bir gün ve vardiyadaki üretim ve prim detayını temsil eden veri transfer nesnesi.
/// </summary>
public class DailyBonusDetailDto
{
    public DateOnly Date { get; set; }
    public Shift Shift { get; set; }
    public int ProducedQuantity { get; set; }
    public int DefectiveQuantity { get; set; }
    public int NetQuantity { get; set; }
    
    // Yüzde olarak (örn: %3.33) veya null
    public decimal? ErrorRatePercent { get; set; }
    
    public int AppliedTarget { get; set; }
    public bool IsNewEmployeeTarget { get; set; }
    public decimal BonusAmount { get; set; }
    public string? NoBonusReason { get; set; }
}
