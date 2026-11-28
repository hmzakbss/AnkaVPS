using AnkaVPS.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;



namespace AnkaVPS.Application.Constants;

/// <summary>
/// Prim hesaplama kurallarına ait tüm sabitleri tek merkezde tutar.
/// Canlı değişiklik gerektiğinde yalnızca bu dosya güncellenir.
/// </summary>
public static class BonusRules
{
    public const decimal MaxErrorRate = 0.05m;          // %5 (bu oranı aşarsa prim yok)
    public const decimal NightShiftMultiplier = 1.20m;  // Gece vardiyasında %20 ek prim
    public const int NewEmployeeDaysLimit = 30;         // İşe giriş günü dahil ilk 30 gün
    public const decimal NewEmployeeTargetRate = 0.70m; // Yeni personelde normal hedefin %70'i
    public const decimal MonthlyBonusCap = 5000m;       // Aylık prim üst sınırı (TL)
    public const int DailyDecimalPlaces = 2;            // Günlük prim yuvarlama basamağı

    /// <summary>
    /// Bir bölüme ait günlük hedef ve hedef üstü birim prim bilgisini taşır.
    /// </summary>
    public sealed record DepartmentRule(int DailyTarget, decimal UnitBonus);

    private static readonly IReadOnlyDictionary<Department, DepartmentRule> DepartmentRules =
        new Dictionary<Department, DepartmentRule>
        {
            [Department.Kesim] = new(DailyTarget: 400, UnitBonus: 0.80m),
            [Department.Dikim] = new(DailyTarget: 250, UnitBonus: 1.50m),
            [Department.Paketleme] = new(DailyTarget: 600, UnitBonus: 0.40m)
        };

    /// <summary>
    /// Verilen bölüm için tanımlı hedef ve birim prim kuralını döndürür.
    /// </summary>
    public static DepartmentRule GetRule(Department department)
    {
        if (!DepartmentRules.TryGetValue(department, out var rule))
        {
            throw new ArgumentOutOfRangeException(nameof(department), department, "Tanımsız bölüm.");
        }

        return rule;
    }
}