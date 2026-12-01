using AnkaVPS.Application.Common;
using AnkaVPS.Application.DTOs;
using AnkaVPS.Application.Interfaces;
using AnkaVPS.Domain.Entities;

namespace AnkaVPS.Application.Services;

/// <summary>
/// Günlük üretim kayıtlarının doğrulanması ve yönetilmesini sağlayan servis sınıfı.
/// </summary>
public class ProductionRecordService : IProductionRecordService
{
    private readonly IProductionRecordRepository _productionRecordRepository;
    private readonly IEmployeeRepository _employeeRepository;

    public ProductionRecordService(
        IProductionRecordRepository productionRecordRepository,
        IEmployeeRepository employeeRepository)
    {
        _productionRecordRepository = productionRecordRepository;
        _employeeRepository = employeeRepository;
    }

    public async Task<IReadOnlyList<ProductionRecordDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var records = await _productionRecordRepository.GetAllAsync(cancellationToken);

        return records.Select(r => new ProductionRecordDto
        {
            Id = r.Id,
            EmployeeId = r.EmployeeId,
            EmployeeName = r.Employee.FullName,
            SicilNo = r.Employee.SicilNo,
            Department = r.Employee.Department,
            Date = r.Date,
            Shift = r.Shift,
            ProducedQuantity = r.ProducedQuantity,
            DefectiveQuantity = r.DefectiveQuantity
        }).ToList();
    }

    public async Task<PagedResult<ProductionRecordDto>> GetPageAsync(int pageNumber, int pageSize, CancellationToken cancellationToken = default)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(pageSize);

        var totalCount = await _productionRecordRepository.CountAsync(cancellationToken);
        var totalPages = totalCount == 0 ? 1 : (totalCount - 1) / pageSize + 1;
        pageNumber = Math.Clamp(pageNumber, 1, totalPages);

        var records = await _productionRecordRepository.GetPageAsync(pageNumber, pageSize, cancellationToken);
        var items = records.Select(r => new ProductionRecordDto
        {
            Id = r.Id,
            EmployeeId = r.EmployeeId,
            EmployeeName = r.Employee.FullName,
            SicilNo = r.Employee.SicilNo,
            Department = r.Employee.Department,
            Date = r.Date,
            Shift = r.Shift,
            ProducedQuantity = r.ProducedQuantity,
            DefectiveQuantity = r.DefectiveQuantity
        }).ToList();

        return new PagedResult<ProductionRecordDto>(items, pageNumber, pageSize, totalCount);
    }

    public async Task<ProductionRecordDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var record = await _productionRecordRepository.GetByIdAsync(id, cancellationToken);
        return record == null ? null : MapToDto(record);
    }

    public async Task<ServiceResult<int>> CreateAsync(CreateProductionRecordDto dto, CancellationToken cancellationToken = default)
    {
        var validationError = await ValidateInputAsync(
            dto.EmployeeId, dto.Date, dto.Shift, dto.ProducedQuantity, dto.DefectiveQuantity,
            excludeRecordId: null, cancellationToken: cancellationToken);
        if (validationError != null)
        {
            return ServiceResult<int>.Fail(validationError);
        }

        var record = new ProductionRecord
        {
            EmployeeId = dto.EmployeeId,
            Date = dto.Date,
            Shift = dto.Shift,
            ProducedQuantity = dto.ProducedQuantity,
            DefectiveQuantity = dto.DefectiveQuantity
        };

        try
        {
            await _productionRecordRepository.AddAsync(record, cancellationToken);
            return ServiceResult<int>.Ok(record.Id);
        }
        catch (InvalidOperationException ex)
        {
            // Repository seviyesinde unique index kısıt ihlali yakalandığında
            return ServiceResult<int>.Fail(ex.Message);
        }
    }

    public async Task<ServiceResult> UpdateAsync(UpdateProductionRecordDto dto, CancellationToken cancellationToken = default)
    {
        var record = await _productionRecordRepository.GetByIdAsync(dto.Id, cancellationToken);
        if (record == null)
        {
            return ServiceResult.Fail("Güncellenmek istenen üretim kaydı bulunamadı.");
        }

        var validationError = await ValidateInputAsync(
            dto.EmployeeId, dto.Date, dto.Shift, dto.ProducedQuantity, dto.DefectiveQuantity,
            excludeRecordId: dto.Id, cancellationToken: cancellationToken);
        if (validationError != null)
        {
            return ServiceResult.Fail(validationError);
        }

        record.EmployeeId = dto.EmployeeId;
        record.Date = dto.Date;
        record.Shift = dto.Shift;
        record.ProducedQuantity = dto.ProducedQuantity;
        record.DefectiveQuantity = dto.DefectiveQuantity;

        try
        {
            await _productionRecordRepository.UpdateAsync(record, cancellationToken);
            return ServiceResult.Ok();
        }
        catch (InvalidOperationException ex)
        {
            return ServiceResult.Fail(ex.Message);
        }
    }

    public async Task<ServiceResult> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var record = await _productionRecordRepository.GetByIdAsync(id, cancellationToken);
        if (record == null)
        {
            return ServiceResult.Fail("Silinmek istenen üretim kaydı bulunamadı.");
        }

        await _productionRecordRepository.DeleteAsync(record, cancellationToken);
        return ServiceResult.Ok();
    }

    private async Task<string?> ValidateInputAsync(
        int employeeId,
        DateOnly date,
        AnkaVPS.Domain.Enums.Shift shift,
        int producedQuantity,
        int defectiveQuantity,
        int? excludeRecordId,
        CancellationToken cancellationToken)
    {
        if (producedQuantity < 0)
            return "Üretilen adet negatif olamaz.";

        if (defectiveQuantity < 0)
            return "Hatalı adet negatif olamaz.";

        if (defectiveQuantity > producedQuantity)
            return "Hatalı adet, üretilen adetten büyük olamaz.";

        var employee = await _employeeRepository.GetByIdAsync(employeeId, cancellationToken);
        if (employee == null)
            return "Seçilen personel sistemde bulunamadı.";

        if (date < employee.HireDate)
            return $"Üretim tarihi ({date:dd.MM.yyyy}), personelin işe giriş tarihinden ({employee.HireDate:dd.MM.yyyy}) önce olamaz.";

        var exists = await _productionRecordRepository.ExistsAsync(
            employeeId, date, shift, excludeRecordId, cancellationToken);
        if (exists)
            return "Bu personel için seçilen tarih ve vardiyada zaten bir üretim kaydı mevcuttur.";

        return null;
    }

    private static ProductionRecordDto MapToDto(ProductionRecord record)
    {
        return new ProductionRecordDto
        {
            Id = record.Id,
            EmployeeId = record.EmployeeId,
            EmployeeName = record.Employee.FullName,
            SicilNo = record.Employee.SicilNo,
            Department = record.Employee.Department,
            Date = record.Date,
            Shift = record.Shift,
            ProducedQuantity = record.ProducedQuantity,
            DefectiveQuantity = record.DefectiveQuantity
        };
    }
}
