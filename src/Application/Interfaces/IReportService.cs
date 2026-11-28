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
}
