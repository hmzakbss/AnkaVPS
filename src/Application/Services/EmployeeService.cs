using AnkaVPS.Application.Common;
using AnkaVPS.Application.DTOs;
using AnkaVPS.Application.Interfaces;
using AnkaVPS.Domain.Entities;

namespace AnkaVPS.Application.Services;

/// <summary>
/// Personel ekleme, güncelleme ve listeleme kurallarını yöneten servis implementasyonu.
/// </summary>
public class EmployeeService : IEmployeeService
{
    private readonly IEmployeeRepository _employeeRepository;

    public EmployeeService(IEmployeeRepository employeeRepository)
    {
        _employeeRepository = employeeRepository;
    }

    public async Task<IReadOnlyList<EmployeeDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var list = await _employeeRepository.GetAllAsync(cancellationToken);
        return list.Select(e => new EmployeeDto
        {
            Id = e.Id,
            SicilNo = e.SicilNo,
            FullName = e.FullName,
            Department = e.Department,
            HireDate = e.HireDate
        }).ToList();
    }

    public async Task<PagedResult<EmployeeDto>> GetPageAsync(int pageNumber, int pageSize, CancellationToken cancellationToken = default)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(pageSize);

        var totalCount = await _employeeRepository.CountAsync(cancellationToken);
        var totalPages = totalCount == 0 ? 1 : (totalCount - 1) / pageSize + 1;
        pageNumber = Math.Clamp(pageNumber, 1, totalPages);

        var employees = await _employeeRepository.GetPageAsync(pageNumber, pageSize, cancellationToken);
        var items = employees.Select(e => new EmployeeDto
        {
            Id = e.Id,
            SicilNo = e.SicilNo,
            FullName = e.FullName,
            Department = e.Department,
            HireDate = e.HireDate
        }).ToList();

        return new PagedResult<EmployeeDto>(items, pageNumber, pageSize, totalCount);
    }

    public async Task<EmployeeDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var employee = await _employeeRepository.GetByIdAsync(id, cancellationToken);
        if (employee == null)
            return null;

        return new EmployeeDto
        {
            Id = employee.Id,
            SicilNo = employee.SicilNo,
            FullName = employee.FullName,
            Department = employee.Department,
            HireDate = employee.HireDate
        };
    }

    public async Task<ServiceResult<int>> CreateAsync(CreateEmployeeDto dto, CancellationToken cancellationToken = default)
    {
        var trimmedSicilNo = dto.SicilNo.Trim();

        // Mükerrer sicil no kontrolü (servis katmanı doğrulaması)
        var exists = await _employeeRepository.ExistsSicilNoAsync(trimmedSicilNo, null, cancellationToken);
        if (exists)
        {
            return ServiceResult<int>.Fail("Bu sicil numarasına sahip bir personel zaten kayıtlıdır.");
        }

        var employee = new Employee
        {
            SicilNo = trimmedSicilNo,
            FullName = dto.FullName.Trim(),
            Department = dto.Department,
            HireDate = dto.HireDate
        };

        try
        {
            await _employeeRepository.AddAsync(employee, cancellationToken);
            return ServiceResult<int>.Ok(employee.Id);
        }
        catch (Exception)
        {
            // DB unique constraint ihlali veya diğer DB hataları durumunda
            var doubleCheck = await _employeeRepository.ExistsSicilNoAsync(trimmedSicilNo, null, cancellationToken);
            if (doubleCheck)
            {
                return ServiceResult<int>.Fail("Bu sicil numarasına sahip bir personel zaten kayıtlıdır.");
            }
            throw;
        }
    }

    public async Task<ServiceResult> UpdateAsync(UpdateEmployeeDto dto, CancellationToken cancellationToken = default)
    {
        var employee = await _employeeRepository.GetByIdAsync(dto.Id, cancellationToken);
        if (employee == null)
        {
            return ServiceResult.Fail("Güncellenmek istenen personel bulunamadı.");
        }

        var trimmedSicilNo = dto.SicilNo.Trim();

        // Kendisi dışındaki personeller arasında mükerrer sicil kontrolü
        var exists = await _employeeRepository.ExistsSicilNoAsync(trimmedSicilNo, dto.Id, cancellationToken);
        if (exists)
        {
            return ServiceResult.Fail("Bu sicil numarasına sahip bir personel zaten kayıtlıdır.");
        }

        employee.SicilNo = trimmedSicilNo;
        employee.FullName = dto.FullName.Trim();
        employee.Department = dto.Department;
        employee.HireDate = dto.HireDate;

        try
        {
            await _employeeRepository.UpdateAsync(employee, cancellationToken);
            return ServiceResult.Ok();
        }
        catch (Exception)
        {
            var doubleCheck = await _employeeRepository.ExistsSicilNoAsync(trimmedSicilNo, dto.Id, cancellationToken);
            if (doubleCheck)
            {
                return ServiceResult.Fail("Bu sicil numarasına sahip bir personel zaten kayıtlıdır.");
            }
            throw;
        }
    }

    public async Task<ServiceResult> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var employee = await _employeeRepository.GetByIdAsync(id, cancellationToken);
        if (employee == null)
        {
            return ServiceResult.Fail("Silinmek istenen personel bulunamadı.");
        }

        if (await _employeeRepository.HasProductionRecordsAsync(id, cancellationToken))
        {
            return ServiceResult.Fail("Üretim geçmişi bulunan personel silinemez.");
        }

        try
        {
            await _employeeRepository.DeleteAsync(employee, cancellationToken);
            return ServiceResult.Ok();
        }
        catch (InvalidOperationException ex)
        {
            return ServiceResult.Fail(ex.Message);
        }
    }
}
