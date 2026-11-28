using AnkaVPS.Domain.Enums;

namespace AnkaVPS.Domain.Entities;

/// <summary>
/// Personelin tek bir vardiya gününe ait üretim verisini temsil eder.
/// </summary>
public class ProductionRecord
{
    public int Id { get; set; }

    public int EmployeeId { get; set; }

    // Nullable uyarısı üretmemesi için EF Core tarafından doldurulacak navigasyon özelliği.
    public Employee Employee { get; set; } = null!;

    public DateOnly Date { get; set; }

    public Shift Shift { get; set; }

    public int ProducedQuantity { get; set; }

    public int DefectiveQuantity { get; set; }
}
