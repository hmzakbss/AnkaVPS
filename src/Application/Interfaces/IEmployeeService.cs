using AnkaVPS.Application.Common;
using AnkaVPS.Application.DTOs;

namespace AnkaVPS.Application.Interfaces;

/// <summary>
/// Personel iş mantığı operasyonlarını tanımlayan servis arayüzü.
/// </summary>
public interface IEmployeeService
{
    Task<IReadOnlyList<EmployeeDto>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<EmployeeDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<ServiceResult<int>> CreateAsync(CreateEmployeeDto dto, CancellationToken cancellationToken = default);
    Task<ServiceResult> UpdateAsync(UpdateEmployeeDto dto, CancellationToken cancellationToken = default);
}
