using AnkaVPS.Application.Models;
using AnkaVPS.Application.Services;
using AnkaVPS.Domain.Enums;

namespace AnkaVPS.Tests;

/// <summary>
/// Saf prim hesaplama motoru (BonusCalculator) için xUnit birim testleri.
/// Veritabanına veya dış servislere dokunmaz.
/// </summary>
public sealed class BonusCalculatorTests
{
    private readonly BonusCalculator _calculator = new();
    private static readonly DateOnly StandardHireDate = new(2025, 1, 1);
    private static readonly DateOnly StandardRecordDate = new(2026, 11, 10);

    [Fact]
    public void CalculateDaily_DikimGunduzDogrulamaOrnegi_60TlHesaplar()
    {
        // Arrange
        var department = Department.Dikim;

        // Act
        var result = _calculator.CalculateDaily(
            department, StandardHireDate, StandardRecordDate, Shift.Gunduz,
            producedQuantity: 300, defectiveQuantity: 10);

        // Assert
        Assert.Equal(290, result.NetQuantity);
        Assert.Equal(250, result.AppliedTarget);
        Assert.Equal(60.00m, result.BonusAmount);
        Assert.Null(result.NoBonusReason);
        Assert.True(result.IsBonusEarned);
    }

    [Fact]
    public void CalculateDaily_KesimGeceDogrulamaOrnegi_7680KrHesaplar()
    {
        // Arrange
        var department = Department.Kesim;

        // Act
        var result = _calculator.CalculateDaily(
            department, StandardHireDate, StandardRecordDate, Shift.Gece,
            producedQuantity: 500, defectiveQuantity: 20);

        // Assert
        Assert.Equal(480, result.NetQuantity);
        Assert.Equal(0.04m, result.ErrorRate);
        Assert.Equal(76.80m, result.BonusAmount);
        Assert.Null(result.NoBonusReason);
    }

    [Fact]
    public void CalculateDaily_HataOraniTamYuzdeBes_PrimVerir()
    {
        // Arrange: 20 / 400 = tam %5
        var department = Department.Dikim;

        // Act
        var result = _calculator.CalculateDaily(
            department, StandardHireDate, StandardRecordDate, Shift.Gunduz,
            producedQuantity: 400, defectiveQuantity: 20);

        // Assert: net 380, hedef 250 -> 130 * 1,50 = 195,00 TL
        Assert.Equal(380, result.NetQuantity);
        Assert.Equal(0.05m, result.ErrorRate);
        Assert.Equal(195.00m, result.BonusAmount);
        Assert.Null(result.NoBonusReason);
    }

    [Fact]
    public void CalculateDaily_HataOraniYuzdeBesiAsarsa_PrimVermezVeNedenYazar()
    {
        // Arrange: 62 / 1000 = %6,2 > %5
        var department = Department.Dikim;

        // Act
        var result = _calculator.CalculateDaily(
            department, StandardHireDate, StandardRecordDate, Shift.Gunduz,
            producedQuantity: 1000, defectiveQuantity: 62);

        // Assert
        Assert.Equal(938, result.NetQuantity);
        Assert.Equal(0m, result.BonusAmount);
        Assert.False(result.IsBonusEarned);
        Assert.Equal("Hata oranı %6,2 > %5", result.NoBonusReason);
    }

    [Fact]
    public void CalculateDaily_UretimSifir_PrimVermezVeNedenYazar()
    {
        // Arrange & Act
        var result = _calculator.CalculateDaily(
            Department.Kesim, StandardHireDate, StandardRecordDate, Shift.Gunduz,
            producedQuantity: 0, defectiveQuantity: 0);

        // Assert
        Assert.Equal(0, result.NetQuantity);
        Assert.Null(result.ErrorRate);
        Assert.Equal(0m, result.BonusAmount);
        Assert.Equal("Üretim 0, hata oranı hesaplanamadı", result.NoBonusReason);
    }

    [Fact]
    public void CalculateDaily_NetAdetHedefeTamEsit_PrimVermezVeNedenYazar()
    {
        // Arrange: net 250 == Dikim hedefi 250
        var result = _calculator.CalculateDaily(
            Department.Dikim, StandardHireDate, StandardRecordDate, Shift.Gunduz,
            producedQuantity: 260, defectiveQuantity: 10);

        // Assert
        Assert.Equal(250, result.NetQuantity);
        Assert.Equal(0m, result.BonusAmount);
        Assert.Equal("Net adet hedefe eşit (250), hedef aşılmadı", result.NoBonusReason);
    }

    [Fact]
    public void CalculateDaily_NetAdetHedefinAltinda_PrimVermezVeNedenYazar()
    {
        // Arrange: net 240 < Dikim hedefi 250
        var result = _calculator.CalculateDaily(
            Department.Dikim, StandardHireDate, StandardRecordDate, Shift.Gunduz,
            producedQuantity: 250, defectiveQuantity: 10);

        // Assert
        Assert.Equal(240, result.NetQuantity);
        Assert.Equal(0m, result.BonusAmount);
        Assert.Equal("Net adet 240 < hedef 250", result.NoBonusReason);
    }

    [Fact]
    public void CalculateDaily_YeniPersonel30uncuGun_IndirimliHedefUygular()
    {
        // Arrange: Giriş + 29 gün = 30. gün (dahil), Dikim hedefi %70 = 175
        var hireDate = new DateOnly(2026, 11, 1);
        var day30 = new DateOnly(2026, 11, 30);

        // Act
        var result = _calculator.CalculateDaily(
            Department.Dikim, hireDate, day30, Shift.Gunduz,
            producedQuantity: 200, defectiveQuantity: 0);

        // Assert: (200 - 175) * 1,50 = 37,50 TL
        Assert.True(result.IsNewEmployeeTarget);
        Assert.Equal(175, result.AppliedTarget);
        Assert.Equal(37.50m, result.BonusAmount);
    }

    [Fact]
    public void CalculateDaily_YeniPersonel30GunIcindeHedefAlti_YeniPersonelNedeniYazar()
    {
        // Arrange: Dikim yeni personel hedefi 175
        var hireDate = new DateOnly(2026, 11, 1);
        var day10 = new DateOnly(2026, 11, 10);

        // Act
        var result = _calculator.CalculateDaily(
            Department.Dikim, hireDate, day10, Shift.Gunduz,
            producedQuantity: 170, defectiveQuantity: 0);

        // Assert
        Assert.Equal(0m, result.BonusAmount);
        Assert.Equal("Net adet 170 < hedef 175 (yeni personel %70)", result.NoBonusReason);
    }

    [Fact]
    public void CalculateDaily_YeniPersonel31inciGun_NormalHedefUygular()
    {
        // Arrange: Giriş + 30 gün = 31. gün -> normal hedef (250)
        var hireDate = new DateOnly(2026, 11, 1);
        var day31 = new DateOnly(2026, 12, 1);

        // Act
        var result = _calculator.CalculateDaily(
            Department.Dikim, hireDate, day31, Shift.Gunduz,
            producedQuantity: 200, defectiveQuantity: 0);

        // Assert
        Assert.False(result.IsNewEmployeeTarget);
        Assert.Equal(250, result.AppliedTarget);
        Assert.Equal(0m, result.BonusAmount);
        Assert.Equal("Net adet 200 < hedef 250", result.NoBonusReason);
    }

    [Fact]
    public void CalculateDaily_GeceVardiyasi_YuzdeYirmiEkPrimVeIkiOndalikVerir()
    {
        // Arrange: Kesim hedef 400, net 401 -> 1 * 0,80 * 1,20 = 0,96 TL
        var result = _calculator.CalculateDaily(
            Department.Kesim, StandardHireDate, StandardRecordDate, Shift.Gece,
            producedQuantity: 401, defectiveQuantity: 0);

        // Assert
        Assert.Equal(0.96m, result.BonusAmount);
    }

    [Theory]
    [InlineData(Department.Kesim, 410, 8.00)]
    [InlineData(Department.Dikim, 260, 15.00)]
    [InlineData(Department.Paketleme, 610, 4.00)]
    public void CalculateDaily_UcBolumBirimPrimi_DogruPrimHesaplar(
        Department department,
        int producedQuantity,
        decimal expectedBonus)
    {
        // Arrange & Act: Her bölümde hedefin 10 adet üstü (hatasız, gündüz)
        var result = _calculator.CalculateDaily(
            department, StandardHireDate, StandardRecordDate, Shift.Gunduz,
            producedQuantity, defectiveQuantity: 0);

        // Assert
        Assert.Equal(expectedBonus, result.BonusAmount);
    }

    [Fact]
    public void CalculateMonthly_Toplam5000Ustu_5000IleSinirlar()
    {
        // Arrange
        var dailyResults = new[]
        {
            new DailyBonusResult { NetQuantity = 500, BonusAmount = 3000.50m },
            new DailyBonusResult { NetQuantity = 450, BonusAmount = 2500.75m }
        };

        // Act
        var monthly = _calculator.CalculateMonthly(dailyResults);

        // Assert
        Assert.Equal(950, monthly.TotalNetQuantity);
        Assert.Equal(5501.25m, monthly.RawTotalBonus);
        Assert.Equal(5000m, monthly.TotalBonus);
        Assert.True(monthly.IsCapped);
    }

    [Fact]
    public void CalculateMonthly_OndalikliToplam_AsagiTamTlyeYuvarlarVeTumNetAdetiToplar()
    {
        // Arrange: Prim çıkmayan gün (240 net, 0 prim) dahil tüm net adetler toplanır
        var dailyResults = new[]
        {
            new DailyBonusResult { NetQuantity = 300, BonusAmount = 199.95m },
            new DailyBonusResult { NetQuantity = 240, BonusAmount = 0m }
        };

        // Act
        var monthly = _calculator.CalculateMonthly(dailyResults);

        // Assert
        Assert.Equal(540, monthly.TotalNetQuantity);
        Assert.Equal(199.95m, monthly.RawTotalBonus);
        Assert.Equal(199m, monthly.TotalBonus);
        Assert.False(monthly.IsCapped);
    }

    [Theory]
    [InlineData(-1, 0, "2026-11-10")]
    [InlineData(100, -1, "2026-11-10")]
    [InlineData(100, 101, "2026-11-10")]
    [InlineData(100, 0, "2024-12-31")]
    public void CalculateDaily_GecersizGirdiler_DogrulamaHatasiFirlatir(
        int producedQuantity,
        int defectiveQuantity,
        string recordDateText)
    {
        // Arrange
        var recordDate = DateOnly.Parse(recordDateText);

        // Act & Assert
        Assert.ThrowsAny<ArgumentException>(() => _calculator.CalculateDaily(
            Department.Dikim, StandardHireDate, recordDate, Shift.Gunduz,
            producedQuantity, defectiveQuantity));
    }
}
