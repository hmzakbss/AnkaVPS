using AnkaVPS.Application.DTOs;
using AnkaVPS.Domain.Enums;

namespace AnkaVPS.Application.Interfaces;

/// <summary>
/// Aylık prim raporlama iş mantığı sözleşmesini tanımlayan servis arayüzü.
/// </summary>
public interface IReportService
{
    /// <summary>
    /// Belirtilen yıl, ay ve opsiyonel departman filtresine göre aylık prim raporunu üretir.
    /// </summary>
    Task<MonthlyReportDto> GetMonthlyReportAsync(int year, int month, Department? departmentFilter = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// Belirtilen personel için seçili ayın gün gün üretim ve prim detayını üretir.
    /// </summary>
    Task<EmployeeMonthlyDetailDto?> GetEmployeeMonthlyDetailAsync(int employeeId, int year, int month, CancellationToken cancellationToken = default);

    /// <summary>
    /// Belirtilen yıl, ay ve opsiyonel departman filtresine göre aylık prim raporunu
    /// Excel dosyası olarak byte dizisi şeklinde üretir.
    /// </summary>
    Task<byte[]> ExportMonthlyReportToExcelAsync(int year, int month, Department? departmentFilter = null, CancellationToken cancellationToken = default);
}
