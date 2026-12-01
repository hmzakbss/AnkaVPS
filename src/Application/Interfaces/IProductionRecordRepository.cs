using AnkaVPS.Domain.Entities;
using AnkaVPS.Domain.Enums;

namespace AnkaVPS.Application.Interfaces;

/// <summary>
/// Günlük üretim kayıtları için veritabanı erişim metotlarını belirten repository arayüzü.
/// </summary>
public interface IProductionRecordRepository
{
    Task<IReadOnlyList<ProductionRecord>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<ProductionRecord>> GetPageAsync(int pageNumber, int pageSize, CancellationToken cancellationToken = default);
    Task<int> CountAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<ProductionRecord>> GetByMonthAsync(int year, int month, CancellationToken cancellationToken = default);
    Task<ProductionRecord?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<bool> ExistsAsync(int employeeId, DateOnly date, Shift shift, int? excludeRecordId = null, CancellationToken cancellationToken = default);
    Task AddAsync(ProductionRecord record, CancellationToken cancellationToken = default);
    Task UpdateAsync(ProductionRecord record, CancellationToken cancellationToken = default);
    Task DeleteAsync(ProductionRecord record, CancellationToken cancellationToken = default);
}
