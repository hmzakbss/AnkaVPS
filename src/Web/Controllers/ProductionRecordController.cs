using AnkaVPS.Application.DTOs;
using AnkaVPS.Application.Interfaces;
using AnkaVPS.Domain.Enums;
using AnkaVPS.Web.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace AnkaVPS.Web.Controllers;

/// <summary>
/// Günlük üretim girişi ve listeleme işlemlerini yöneten MVC Controller sınıfı.
/// Katmanlı mimari uyarınca iş kuralı yürütmez; servis sonuçlarını ViewModel'lere aktarır.
/// </summary>
public class ProductionRecordController : Controller
{
    private readonly IProductionRecordService _productionRecordService;
    private readonly IEmployeeService _employeeService;

    public ProductionRecordController(
        IProductionRecordService productionRecordService,
        IEmployeeService employeeService)
    {
        _productionRecordService = productionRecordService;
        _employeeService = employeeService;
    }

    // GET: /ProductionRecord
    public async Task<IActionResult> Index(int page = 1, CancellationToken cancellationToken = default)
    {
        var result = await _productionRecordService.GetPageAsync(page, PaginationViewModel.DefaultPageSize, cancellationToken);
        var model = new ProductionRecordListViewModel
        {
            Records = result.Items.Select(r => new ProductionRecordListItemViewModel
            {
                Id = r.Id,
                EmployeeId = r.EmployeeId,
                EmployeeName = r.EmployeeName,
                SicilNo = r.SicilNo,
                Department = r.Department,
                Date = r.Date,
                Shift = r.Shift,
                ProducedQuantity = r.ProducedQuantity,
                DefectiveQuantity = r.DefectiveQuantity
            }).ToList(),
            SuccessMessage = TempData["SuccessMessage"] as string,
            ErrorMessage = TempData["ErrorMessage"] as string,
            Pagination = new PaginationViewModel
            {
                PageNumber = result.PageNumber,
                PageSize = result.PageSize,
                TotalCount = result.TotalCount
            }
        };

        return View(model);
    }

    // GET: /ProductionRecord/Create
    public async Task<IActionResult> Create()
    {
        var model = new ProductionRecordCreateViewModel();
        await PopulateEmployeeListAsync(model);
        return View(model);
    }

    // GET: /ProductionRecord/Edit/5
    public async Task<IActionResult> Edit(int id, int page = 1)
    {
        var record = await _productionRecordService.GetByIdAsync(id);
        if (record == null)
        {
            return NotFound();
        }

        var model = new ProductionRecordCreateViewModel
        {
            Id = record.Id,
            ReturnPage = Math.Max(1, page),
            EmployeeId = record.EmployeeId,
            Date = record.Date,
            Shift = record.Shift,
            ProducedQuantity = record.ProducedQuantity,
            DefectiveQuantity = record.DefectiveQuantity
        };
        await PopulateEmployeeListAsync(model);
        return View("Create", model);
    }

    // POST: /ProductionRecord/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(ProductionRecordCreateViewModel model)
    {
        if (!ModelState.IsValid)
        {
            await PopulateEmployeeListAsync(model);
            return View(model);
        }

        var dto = new CreateProductionRecordDto
        {
            EmployeeId = model.EmployeeId!.Value,
            Date = model.Date,
            Shift = model.Shift,
            ProducedQuantity = model.ProducedQuantity,
            DefectiveQuantity = model.DefectiveQuantity
        };

        var result = await _productionRecordService.CreateAsync(dto);
        if (!result.Success)
        {
            ModelState.AddModelError(string.Empty, result.ErrorMessage ?? "Kayıt sırasında bir hata oluştu.");
            await PopulateEmployeeListAsync(model);
            return View(model);
        }

        TempData["SuccessMessage"] = "Üretim kaydı başarıyla eklendi.";
        return RedirectToAction(nameof(Index));
    }

    // POST: /ProductionRecord/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, ProductionRecordCreateViewModel model)
    {
        if (model.Id != id)
        {
            return BadRequest();
        }

        if (!ModelState.IsValid)
        {
            await PopulateEmployeeListAsync(model);
            return View("Create", model);
        }

        var dto = new UpdateProductionRecordDto
        {
            Id = id,
            EmployeeId = model.EmployeeId!.Value,
            Date = model.Date,
            Shift = model.Shift,
            ProducedQuantity = model.ProducedQuantity,
            DefectiveQuantity = model.DefectiveQuantity
        };

        var result = await _productionRecordService.UpdateAsync(dto);
        if (!result.Success)
        {
            ModelState.AddModelError(string.Empty, result.ErrorMessage ?? "Kayıt güncellenemedi.");
            await PopulateEmployeeListAsync(model);
            return View("Create", model);
        }

        TempData["SuccessMessage"] = "Üretim kaydı başarıyla güncellendi.";
        return RedirectToAction(nameof(Index), new { page = Math.Max(1, model.ReturnPage) });
    }

    // POST: /ProductionRecord/Delete/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id, int page = 1, CancellationToken cancellationToken = default)
    {
        var result = await _productionRecordService.DeleteAsync(id, cancellationToken);
        if (result.Success)
        {
            TempData["SuccessMessage"] = "Üretim kaydı başarıyla silindi.";
        }
        else
        {
            TempData["ErrorMessage"] = result.ErrorMessage ?? "Üretim kaydı silinemedi.";
        }

        return RedirectToAction(nameof(Index), new { page = Math.Max(1, page) });
    }

    /// <summary>
    /// Personel seçim dropdown listesini doldurur.
    /// </summary>
    private async Task PopulateEmployeeListAsync(ProductionRecordCreateViewModel model)
    {
        var employees = await _employeeService.GetAllAsync();
        model.EmployeeList = employees.Select(e => new SelectListItem
        {
            Value = e.Id.ToString(),
            Text = $"{e.SicilNo} - {e.FullName} ({GetDepartmentDisplayName(e.Department)})"
        }).ToList();
    }

    private static string GetDepartmentDisplayName(Department department)
    {
        return department switch
        {
            Department.Kesim => "Kesim",
            Department.Dikim => "Dikim",
            Department.Paketleme => "Paketleme",
            _ => department.ToString()
        };
    }
}
