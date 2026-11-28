using AnkaVPS.Application.Models;
using AnkaVPS.Domain.Enums;

namespace AnkaVPS.Application.Interfaces;

/// <summary>
/// Veritabanı, HTTP ve sistem saatinden bağımsız saf prim hesaplama sözleşmesini tanımlar.
/// </summary>
public interface IBonusCalculator
{
    /// <summary>
    /// Tek bir vardiya üretim kaydı için günlük prim ve varsa prim çıkmama nedenini hesaplar.
    /// </summary>
    DailyBonusResult CalculateDaily(
        Department department,
        DateOnly hireDate,
        DateOnly recordDate,
        Shift shift,
        int producedQuantity,
        int defectiveQuantity);

    /// <summary>
    /// Günlük prim sonuçlarını toplayarak aylık üst sınır ve aşağı yuvarlama kurallarını uygular.
    /// </summary>
    MonthlyBonusResult CalculateMonthly(IEnumerable<DailyBonusResult> dailyResults);
}
