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
    public async Task<IActionResult> Index()
    {
        var records = await _productionRecordService.GetAllAsync();
        var model = new ProductionRecordListViewModel
        {
            Records = records.Select(r => new ProductionRecordListItemViewModel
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
            SuccessMessage = TempData["SuccessMessage"] as string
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
