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

    public async Task<ServiceResult<int>> CreateAsync(CreateProductionRecordDto dto, CancellationToken cancellationToken = default)
    {
        // 1. Temel miktar doğrulamaları
        if (dto.ProducedQuantity < 0)
        {
            return ServiceResult<int>.Fail("Üretilen adet negatif olamaz.");
        }

        if (dto.DefectiveQuantity < 0)
        {
            return ServiceResult<int>.Fail("Hatalı adet negatif olamaz.");
        }

        if (dto.DefectiveQuantity > dto.ProducedQuantity)
        {
            return ServiceResult<int>.Fail("Hatalı adet, üretilen adetten büyük olamaz.");
        }

        // 2. Personel varlığı ve işe giriş tarihi kontrolü
        var employee = await _employeeRepository.GetByIdAsync(dto.EmployeeId, cancellationToken);
        if (employee == null)
        {
            return ServiceResult<int>.Fail("Seçilen personel sistemde bulunamadı.");
        }

        if (dto.Date < employee.HireDate)
        {
            return ServiceResult<int>.Fail($"Üretim tarihi ({dto.Date:dd.MM.yyyy}), personelin işe giriş tarihinden ({employee.HireDate:dd.MM.yyyy}) önce olamaz.");
        }

        // 3. Mükerrer kayıt kontrolü (Aynı Personel + Gün + Vardiya)
        var exists = await _productionRecordRepository.ExistsAsync(dto.EmployeeId, dto.Date, dto.Shift, cancellationToken);
        if (exists)
        {
            return ServiceResult<int>.Fail("Bu personel için seçilen tarih ve vardiyada zaten bir üretim kaydı mevcuttur.");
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
}
