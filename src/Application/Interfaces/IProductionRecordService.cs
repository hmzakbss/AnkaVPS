using AnkaVPS.Application.Common;
using AnkaVPS.Application.DTOs;

namespace AnkaVPS.Application.Interfaces;

/// <summary>
/// Günlük üretim kaydı iş mantığı operasyonlarını tanımlayan servis arayüzü.
/// </summary>
public interface IProductionRecordService
{
    Task<IReadOnlyList<ProductionRecordDto>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<PagedResult<ProductionRecordDto>> GetPageAsync(int pageNumber, int pageSize, CancellationToken cancellationToken = default);
    Task<ProductionRecordDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<ServiceResult<int>> CreateAsync(CreateProductionRecordDto dto, CancellationToken cancellationToken = default);
    Task<ServiceResult> UpdateAsync(UpdateProductionRecordDto dto, CancellationToken cancellationToken = default);
    Task<ServiceResult> DeleteAsync(int id, CancellationToken cancellationToken = default);
}
