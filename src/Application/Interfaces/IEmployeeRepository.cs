using AnkaVPS.Domain.Entities;

namespace AnkaVPS.Application.Interfaces;

/// <summary>
/// Personel veritabanı erişim metotlarını belirten repository arayüzü.
/// </summary>
public interface IEmployeeRepository
{
    Task<IReadOnlyList<Employee>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<Employee?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<bool> ExistsSicilNoAsync(string sicilNo, int? excludeEmployeeId = null, CancellationToken cancellationToken = default);
    Task AddAsync(Employee employee, CancellationToken cancellationToken = default);
    Task UpdateAsync(Employee employee, CancellationToken cancellationToken = default);
}
