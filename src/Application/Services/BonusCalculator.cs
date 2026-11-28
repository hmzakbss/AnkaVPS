using System.Globalization;
using AnkaVPS.Application.Constants;
using AnkaVPS.Application.Interfaces;
using AnkaVPS.Application.Models;
using AnkaVPS.Domain.Enums;

namespace AnkaVPS.Application.Services;

/// <summary>
/// Prim kurallarını uygulayan saf hesaplama servisidir; veritabanı, HTTP veya saat bağımlılığı yoktur.
/// </summary>
public sealed class BonusCalculator : IBonusCalculator
{
    private static readonly CultureInfo TurkishCulture = CultureInfo.GetCultureInfo("tr-TR");

    /// <summary>
    /// Günlük vardiya kaydı için net adet, hata oranı, uygulanan hedef ve prim tutarını hesaplar.
    /// </summary>
    public DailyBonusResult CalculateDaily(
        Department department,
        DateOnly hireDate,
        DateOnly recordDate,
        Shift shift,
        int producedQuantity,
        int defectiveQuantity)
    {
        ValidateInputs(hireDate, recordDate, shift, producedQuantity, defectiveQuantity);

        var rule = BonusRules.GetRule(department);
        var (appliedTarget, isNewEmployee) = ResolveTarget(rule.DailyTarget, hireDate, recordDate);

        // 1. Net adet hesabı
        int netQuantity = producedQuantity - defectiveQuantity;

        // 2. Üretim sıfır ise hata oranı tanımsızdır, prim verilmez
        if (producedQuantity == 0)
        {
            return new DailyBonusResult
            {
                NetQuantity = 0,
                ErrorRate = null,
                AppliedTarget = appliedTarget,
                IsNewEmployeeTarget = isNewEmployee,
                BonusAmount = 0m,
                NoBonusReason = "Üretim 0, hata oranı hesaplanamadı"
            };
        }

        // 3. Hata oranı %5 sınırını aşarsa o gün prim yoktur
        decimal errorRate = (decimal)defectiveQuantity / producedQuantity;
        if (errorRate > BonusRules.MaxErrorRate)
        {
            string actualPercent = FormatPercent(errorRate);
            string limitPercent = FormatPercent(BonusRules.MaxErrorRate);

            return new DailyBonusResult
            {
                NetQuantity = netQuantity,
                ErrorRate = errorRate,
                AppliedTarget = appliedTarget,
                IsNewEmployeeTarget = isNewEmployee,
                BonusAmount = 0m,
                NoBonusReason = $"Hata oranı %{actualPercent} > %{limitPercent}"
            };
        }

        // 4-5. Net adet uygulanan hedefin altında veya tam eşitse prim çıkmaz
        if (netQuantity < appliedTarget)
        {
            return new DailyBonusResult
            {
                NetQuantity = netQuantity,
                ErrorRate = errorRate,
                AppliedTarget = appliedTarget,
                IsNewEmployeeTarget = isNewEmployee,
                BonusAmount = 0m,
                NoBonusReason = BuildTargetReason($"Net adet {netQuantity} < hedef {appliedTarget}", isNewEmployee)
            };
        }

        if (netQuantity == appliedTarget)
        {
            return new DailyBonusResult
            {
                NetQuantity = netQuantity,
                ErrorRate = errorRate,
                AppliedTarget = appliedTarget,
                IsNewEmployeeTarget = isNewEmployee,
                BonusAmount = 0m,
                NoBonusReason = BuildTargetReason($"Net adet hedefe eşit ({appliedTarget}), hedef aşılmadı", isNewEmployee)
            };
        }

        // 6-7. Hedef üstü prim hesabı, gece çarpanı ve 2 ondalığa yuvarlama
        decimal rawBonus = (netQuantity - appliedTarget) * rule.UnitBonus;
        if (shift == Shift.Gece)
        {
            rawBonus *= BonusRules.NightShiftMultiplier;
        }

        decimal roundedBonus = Math.Round(rawBonus, BonusRules.DailyDecimalPlaces, MidpointRounding.AwayFromZero);

        return new DailyBonusResult
        {
            NetQuantity = netQuantity,
            ErrorRate = errorRate,
            AppliedTarget = appliedTarget,
            IsNewEmployeeTarget = isNewEmployee,
            BonusAmount = roundedBonus,
            NoBonusReason = null
        };
    }

    /// <summary>
    /// Günlük prim sonuçlarını toplar; önce 5.000 TL üst sınırını, ardından aşağı tam TL yuvarlamasını uygular.
    /// </summary>
    public MonthlyBonusResult CalculateMonthly(IEnumerable<DailyBonusResult> dailyResults)
    {
        ArgumentNullException.ThrowIfNull(dailyResults);

        int totalNetQuantity = 0;
        decimal rawTotalBonus = 0m;

        foreach (var daily in dailyResults)
        {
            if (daily is null)
            {
                continue;
            }

            // Prim çıkmayan günler dahil tüm net adetler aylık toplama katılır.
            totalNetQuantity += daily.NetQuantity;
            rawTotalBonus += daily.BonusAmount;
        }

        // Kural sırası: önce aylık üst sınır (5.000 TL), sonra aşağı tam TL'ye yuvarlama.
        bool isCapped = rawTotalBonus > BonusRules.MonthlyBonusCap;
        decimal cappedBonus = isCapped ? BonusRules.MonthlyBonusCap : rawTotalBonus;
        decimal totalBonus = Math.Floor(cappedBonus);

        return new MonthlyBonusResult
        {
            TotalNetQuantity = totalNetQuantity,
            RawTotalBonus = rawTotalBonus,
            TotalBonus = totalBonus,
            IsCapped = isCapped
        };
    }

    private static void ValidateInputs(
        DateOnly hireDate,
        DateOnly recordDate,
        Shift shift,
        int producedQuantity,
        int defectiveQuantity)
    {
        if (producedQuantity < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(producedQuantity), "Üretilen adet negatif olamaz.");
        }

        if (defectiveQuantity < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(defectiveQuantity), "Hatalı adet negatif olamaz.");
        }

        if (defectiveQuantity > producedQuantity)
        {
            throw new ArgumentException("Hatalı adet üretilen adetten büyük olamaz.", nameof(defectiveQuantity));
        }

        if (recordDate < hireDate)
        {
            throw new ArgumentException("Üretim tarihi işe giriş tarihinden önce olamaz.", nameof(recordDate));
        }

        if (!Enum.IsDefined(shift))
        {
            throw new ArgumentOutOfRangeException(nameof(shift), shift, "Tanımsız vardiya.");
        }
    }

    private static (int AppliedTarget, bool IsNewEmployee) ResolveTarget(
        int standardTarget,
        DateOnly hireDate,
        DateOnly recordDate)
    {
        // İşe giriş günü dahil ilk 30 gün (0..29 gün farkı, yani 30. gün dahil, 31. gün değil).
        int daysSinceHire = recordDate.DayNumber - hireDate.DayNumber;
        bool isNewEmployee = daysSinceHire < BonusRules.NewEmployeeDaysLimit;

        if (!isNewEmployee)
        {
            return (standardTarget, false);
        }

        int reducedTarget = (int)Math.Round(
            standardTarget * BonusRules.NewEmployeeTargetRate,
            0,
            MidpointRounding.AwayFromZero);

        return (reducedTarget, true);
    }

    private static string BuildTargetReason(string baseReason, bool isNewEmployee)
    {
        if (!isNewEmployee)
        {
            return baseReason;
        }

        string ratePercent = FormatPercent(BonusRules.NewEmployeeTargetRate);
        return $"{baseReason} (yeni personel %{ratePercent})";
    }

    private static string FormatPercent(decimal rate)
    {
        return (rate * 100m).ToString("0.##", TurkishCulture);
    }
}
