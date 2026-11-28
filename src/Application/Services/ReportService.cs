using AnkaVPS.Application.DTOs;
using AnkaVPS.Application.Interfaces;
using AnkaVPS.Domain.Enums;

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
}
