namespace AnkaVPS.Application.Models;

/// <summary>
/// Bir personelin seçili aydaki toplam üretim ve prim sonucunu temsil eder.
/// </summary>
public sealed class MonthlyBonusResult
{
    // Prim çıkmayan günler dahil tüm net adetlerin toplamı.
    public int TotalNetQuantity { get; init; }

    // Üst sınır ve aşağı yuvarlama uygulanmadan önceki günlük prim toplamı.
    public decimal RawTotalBonus { get; init; }

    // Önce 5.000 TL ile sınırlandırılmış, ardından aşağı tam TL'ye yuvarlanmış nihai aylık prim.
    public decimal TotalBonus { get; init; }

    public bool IsCapped { get; init; }
}
