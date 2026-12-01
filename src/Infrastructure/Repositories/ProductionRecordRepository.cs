using AnkaVPS.Application.Interfaces;
using AnkaVPS.Domain.Entities;
using AnkaVPS.Domain.Enums;
using AnkaVPS.Infrastructure.Data;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace AnkaVPS.Infrastructure.Repositories;

/// <summary>
/// ProductionRecord varlığı için Entity Framework Core veri erişim işlemlerini gerçekleştirir.
/// </summary>
public class ProductionRecordRepository : IProductionRecordRepository
{
    private readonly AppDbContext _context;

    public ProductionRecordRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<ProductionRecord>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _context.ProductionRecords
            .AsNoTracking()
            .Include(r => r.Employee)
            .OrderByDescending(r => r.Date)
            .ThenBy(r => r.Employee.FullName)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<ProductionRecord>> GetPageAsync(int pageNumber, int pageSize, CancellationToken cancellationToken = default)
    {
        var skip = (int)Math.Min((long)Math.Max(0, pageNumber - 1) * pageSize, int.MaxValue);
        return await _context.ProductionRecords
            .AsNoTracking()
            .Include(r => r.Employee)
            .OrderByDescending(r => r.Date)
            .ThenBy(r => r.Employee.FullName)
            .Skip(skip)
            .Take(pageSize)
            .ToListAsync(cancellationToken);
    }

    public Task<int> CountAsync(CancellationToken cancellationToken = default)
    {
        return _context.ProductionRecords.CountAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<ProductionRecord>> GetByMonthAsync(int year, int month, CancellationToken cancellationToken = default)
    {
        var startDate = new DateOnly(year, month, 1);
        var endDate = startDate.AddMonths(1).AddDays(-1);

        return await _context.ProductionRecords
            .AsNoTracking()
            .Include(r => r.Employee)
            .Where(r => r.Date >= startDate && r.Date <= endDate)
            .OrderBy(r => r.Date)
            .ToListAsync(cancellationToken);
    }

    public async Task<ProductionRecord?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return await _context.ProductionRecords
            .Include(r => r.Employee)
            .FirstOrDefaultAsync(r => r.Id == id, cancellationToken);
    }

    public async Task<bool> ExistsAsync(int employeeId, DateOnly date, Shift shift, int? excludeRecordId = null, CancellationToken cancellationToken = default)
    {
        var query = _context.ProductionRecords
            .AsNoTracking()
            .Where(r => r.EmployeeId == employeeId && r.Date == date && r.Shift == shift);

        if (excludeRecordId.HasValue)
        {
            query = query.Where(r => r.Id != excludeRecordId.Value);
        }

        return await query.AnyAsync(cancellationToken);
    }

    public async Task AddAsync(ProductionRecord record, CancellationToken cancellationToken = default)
    {
        try
        {
            await _context.ProductionRecords.AddAsync(record, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException ex) when (IsUniqueConstraintViolation(ex))
        {
            // SQLite unique constraint ihlali durumunda anlaşılır hata fırlat
            throw new InvalidOperationException("Bu personel için seçilen tarih ve vardiyada zaten bir üretim kaydı mevcuttur.", ex);
        }
    }

    public async Task UpdateAsync(ProductionRecord record, CancellationToken cancellationToken = default)
    {
        try
        {
            _context.Entry(record).State = EntityState.Modified;
            await _context.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException ex) when (IsUniqueConstraintViolation(ex))
        {
            throw new InvalidOperationException("Bu personel için seçilen tarih ve vardiyada zaten bir üretim kaydı mevcuttur.", ex);
        }
    }

    public async Task DeleteAsync(ProductionRecord record, CancellationToken cancellationToken = default)
    {
        _context.ProductionRecords.Remove(record);
        await _context.SaveChangesAsync(cancellationToken);
    }

    private static bool IsUniqueConstraintViolation(DbUpdateException ex)
    {
        if (ex.InnerException is SqliteException sqliteEx && sqliteEx.SqliteErrorCode == 19) // SQLITE_CONSTRAINT
        {
            return true;
        }

        return false;
    }
}
