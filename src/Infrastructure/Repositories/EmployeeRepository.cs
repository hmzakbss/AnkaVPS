using AnkaVPS.Application.Interfaces;
using AnkaVPS.Domain.Entities;
using AnkaVPS.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace AnkaVPS.Infrastructure.Repositories;

/// <summary>
/// Employee varlığı için Entity Framework Core veri erişim işlemlerini gerçekleştirir.
/// </summary>
public class EmployeeRepository : IEmployeeRepository
{
    private readonly AppDbContext _context;

    public EmployeeRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<Employee>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Employees
            .AsNoTracking()
            .OrderBy(e => e.Id)
            .ToListAsync(cancellationToken);
    }

    public async Task<Employee?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return await _context.Employees
            .FirstOrDefaultAsync(e => e.Id == id, cancellationToken);
    }

    public async Task<bool> ExistsSicilNoAsync(string sicilNo, int? excludeEmployeeId = null, CancellationToken cancellationToken = default)
    {
        var query = _context.Employees.AsNoTracking().Where(e => e.SicilNo == sicilNo);
        if (excludeEmployeeId.HasValue)
        {
            query = query.Where(e => e.Id != excludeEmployeeId.Value);
        }

        return await query.AnyAsync(cancellationToken);
    }

    public async Task AddAsync(Employee employee, CancellationToken cancellationToken = default)
    {
        await _context.Employees.AddAsync(employee, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task UpdateAsync(Employee employee, CancellationToken cancellationToken = default)
    {
        _context.Employees.Update(employee);
        await _context.SaveChangesAsync(cancellationToken);
    }
}
