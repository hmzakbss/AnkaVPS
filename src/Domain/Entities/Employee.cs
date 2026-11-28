using AnkaVPS.Domain.Enums;

namespace AnkaVPS.Domain.Entities;

/// <summary>
/// Üretim tesisindeki bir personeli temsil eder.
/// </summary>
public class Employee
{
    public int Id { get; set; }

    // Benzersiz sicil numarası (veritabanı seviyesinde unique index ile korunacak).
    public string SicilNo { get; set; } = string.Empty;

    public string FullName { get; set; } = string.Empty;

    public Department Department { get; set; }

    // İlk 30 gün yeni personel hedef indirimi bu tarihe göre hesaplanır.
    public DateOnly HireDate { get; set; }

    public ICollection<ProductionRecord> ProductionRecords { get; set; } = new List<ProductionRecord>();
}
