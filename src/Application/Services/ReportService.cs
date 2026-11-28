using AnkaVPS.Application.DTOs;
using AnkaVPS.Application.Interfaces;
using AnkaVPS.Domain.Enums;
using ClosedXML.Excel;

namespace AnkaVPS.Application.Services;

/// <summary>
/// Aylık prim ve üretim istatistiklerini hesaplayarak raporlayan servis sınıfı.
/// </summary>
public class ReportService : IReportService
{
    private readonly IProductionRecordRepository _recordRepository;
    private readonly IEmployeeRepository _employeeRepository;
    private readonly IBonusCalculator _bonusCalculator;

    public ReportService(
        IProductionRecordRepository recordRepository,
        IEmployeeRepository employeeRepository,
        IBonusCalculator bonusCalculator)
    {
        _recordRepository = recordRepository;
        _employeeRepository = employeeRepository;
        _bonusCalculator = bonusCalculator;
    }

    public async Task<MonthlyReportDto> GetMonthlyReportAsync(
        int year,
        int month,
        Department? departmentFilter = null,
        CancellationToken cancellationToken = default)
    {
        // 1. İlgili ayın üretim kayıtlarını veritabanından çek
        var monthlyRecords = await _recordRepository.GetByMonthAsync(year, month, cancellationToken);

        // 2. Personel listesini al (departman filtresi varsa uygula)
        var allEmployees = await _employeeRepository.GetAllAsync(cancellationToken);
        var filteredEmployees = departmentFilter.HasValue
            ? allEmployees.Where(e => e.Department == departmentFilter.Value).ToList()
            : allEmployees.ToList();

        // Personel bazında kayıtları grupla
        var recordsByEmployee = monthlyRecords
            .GroupBy(r => r.EmployeeId)
            .ToDictionary(g => g.Key, g => g.ToList());

        var items = new List<EmployeeMonthlySummaryDto>();

        foreach (var employee in filteredEmployees.OrderBy(e => e.SicilNo))
        {
            recordsByEmployee.TryGetValue(employee.Id, out var employeeRecords);
            employeeRecords ??= new();

            // Günlük prim sonuçlarını hesapla
            var dailyResults = employeeRecords.Select(record =>
                _bonusCalculator.CalculateDaily(
                    employee.Department, // Güncel bölüm kuralına göre
                    employee.HireDate,
                    record.Date,
                    record.Shift,
                    record.ProducedQuantity,
                    record.DefectiveQuantity)
            ).ToList();

            // Aylık toplam net adet ve prim hesapla (5.000 TL tavan ve aşağı yuvarlama kurallarıyla)
            var monthlyBonus = _bonusCalculator.CalculateMonthly(dailyResults);

            items.Add(new EmployeeMonthlySummaryDto
            {
                EmployeeId = employee.Id,
                SicilNo = employee.SicilNo,
                FullName = employee.FullName,
                Department = employee.Department,
                TotalNetQuantity = monthlyBonus.TotalNetQuantity,
                TotalBonus = monthlyBonus.TotalBonus
            });
        }

        return new MonthlyReportDto
        {
            Year = year,
            Month = month,
            DepartmentFilter = departmentFilter,
            Items = items,
            GrandTotalNetQuantity = items.Sum(i => i.TotalNetQuantity),
            GrandTotalBonus = items.Sum(i => i.TotalBonus)
        };
    }

    public async Task<EmployeeMonthlyDetailDto?> GetEmployeeMonthlyDetailAsync(        int employeeId,
        int year,
        int month,
        CancellationToken cancellationToken = default)
    {
        // 1. Personel bilgisini al
        var employee = await _employeeRepository.GetByIdAsync(employeeId, cancellationToken);
        if (employee == null)
        {
            return null;
        }

        // 2. İlgili ayın üretim kayıtlarını çek ve personelin kayıtlarını filtrele
        var monthlyRecords = await _recordRepository.GetByMonthAsync(year, month, cancellationToken);
        var employeeRecords = monthlyRecords
            .Where(r => r.EmployeeId == employeeId)
            .OrderBy(r => r.Date)
            .ThenBy(r => r.Shift)
            .ToList();

        var dailyDetails = new List<DailyBonusDetailDto>();
        var dailyResults = new List<AnkaVPS.Application.Models.DailyBonusResult>();

        foreach (var record in employeeRecords)
        {
            // Günlük prim hesaplama motorunu çağır
            var result = _bonusCalculator.CalculateDaily(
                employee.Department,
                employee.HireDate,
                record.Date,
                record.Shift,
                record.ProducedQuantity,
                record.DefectiveQuantity);

            dailyResults.Add(result);

            dailyDetails.Add(new DailyBonusDetailDto
            {
                Date = record.Date,
                Shift = record.Shift,
                ProducedQuantity = record.ProducedQuantity,
                DefectiveQuantity = record.DefectiveQuantity,
                NetQuantity = result.NetQuantity,
                ErrorRatePercent = result.ErrorRate.HasValue ? result.ErrorRate.Value * 100m : null,
                AppliedTarget = result.AppliedTarget,
                IsNewEmployeeTarget = result.IsNewEmployeeTarget,
                BonusAmount = result.BonusAmount,
                NoBonusReason = result.NoBonusReason
            });
        }

        // Aylık toplam net adet ve prim (tavan 5.000 TL ve aşağı yuvarlama kurallarıyla)
        var monthlyBonus = _bonusCalculator.CalculateMonthly(dailyResults);

        return new EmployeeMonthlyDetailDto
        {
            EmployeeId = employee.Id,
            SicilNo = employee.SicilNo,
            FullName = employee.FullName,
            Department = employee.Department,
            HireDate = employee.HireDate,
            Year = year,
            Month = month,
            TotalNetQuantity = monthlyBonus.TotalNetQuantity,
            TotalBonus = monthlyBonus.TotalBonus,
            DailyDetails = dailyDetails
        };
    }

    /// <summary>
    /// Aylık prim raporunu ClosedXML kullanarak Excel dosyası (byte dizisi) olarak üretir.
    /// İçerik üretimi tamamen bu servis metodunda gerçekleşir; controller yalnızca dönen byte[]'i iletir.
    /// </summary>
    public async Task<byte[]> ExportMonthlyReportToExcelAsync(
        int year,
        int month,
        Department? departmentFilter = null,
        CancellationToken cancellationToken = default)
    {
        // Mevcut rapor verilerini al (hesaplama mantığı tekrarlanmaz)
        var report = await GetMonthlyReportAsync(year, month, departmentFilter, cancellationToken);

        // tr-TR kültürü; para/sayı biçimlendirmesi için
        var trTR = new System.Globalization.CultureInfo("tr-TR");

        using var workbook = new XLWorkbook();
        var ws = workbook.Worksheets.Add("Prim Raporu");

        // --- Başlık satırı ---
        var headers = new[] { "Sicil No", "Ad Soyad", "Bölüm", "Toplam Net Adet", "Toplam Prim ₺" };
        for (int col = 1; col <= headers.Length; col++)
        {
            ws.Cell(1, col).Value = headers[col - 1];
            ws.Cell(1, col).Style.Font.Bold = true;
            ws.Cell(1, col).Style.Fill.BackgroundColor = XLColor.FromHtml("#343a40"); // Koyu gri (table-dark)
            ws.Cell(1, col).Style.Font.FontColor = XLColor.White;
            ws.Cell(1, col).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
        }

        // --- Veri satırları ---
        int row = 2;
        foreach (var item in report.Items)
        {
            ws.Cell(row, 1).Value = item.SicilNo;
            ws.Cell(row, 2).Value = item.FullName;
            ws.Cell(row, 3).Value = item.Department.ToString();
            ws.Cell(row, 4).Value = item.TotalNetQuantity;
            ws.Cell(row, 5).Value = item.TotalBonus;

            // Sayısal sütunları tr-TR formatı: N0 ve #.##0,00 ₺
            ws.Cell(row, 4).Style.NumberFormat.Format = "#,##0";
            ws.Cell(row, 5).Style.NumberFormat.Format = "#,##0.00\" ₺\"";

            // Hizalama
            ws.Cell(row, 4).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Right;
            ws.Cell(row, 5).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Right;

            row++;
        }

        // --- Genel toplam satırı (varsa) ---
        if (report.Items.Count > 0)
        {
            ws.Cell(row, 3).Value = "Genel Toplam:";
            ws.Cell(row, 3).Style.Font.Bold = true;
            ws.Cell(row, 3).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Right;

            ws.Cell(row, 4).Value = report.GrandTotalNetQuantity;
            ws.Cell(row, 4).Style.Font.Bold = true;
            ws.Cell(row, 4).Style.NumberFormat.Format = "#,##0";
            ws.Cell(row, 4).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Right;

            ws.Cell(row, 5).Value = report.GrandTotalBonus;
            ws.Cell(row, 5).Style.Font.Bold = true;
            ws.Cell(row, 5).Style.NumberFormat.Format = "#,##0.00\" ₺\"";
            ws.Cell(row, 5).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Right;
        }

        // --- Sütun genişliklerini içeriğe göre ayarla ---
        ws.Columns().AdjustToContents();

        // Byte dizisi olarak döndür (Stream'i hafızada tut, dosyaya yazma)
        using var stream = new System.IO.MemoryStream();
        workbook.SaveAs(stream);
        return stream.ToArray();
    }
}
