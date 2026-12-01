using AnkaVPS.Application.DTOs;
using AnkaVPS.Application.Interfaces;
using AnkaVPS.Web.Models;
using Microsoft.AspNetCore.Mvc;

namespace AnkaVPS.Web.Controllers;

/// <summary>
/// Personel listeleme, ekleme ve düzenleme işlemlerini yöneten MVC Controller sınıfı.
/// Katmanlı mimari gereği iş mantığı içermez; istekleri servis katmanına yönlendirir.
/// </summary>
public class EmployeeController : Controller
{
    private readonly IEmployeeService _employeeService;

    public EmployeeController(IEmployeeService employeeService)
    {
        _employeeService = employeeService;
    }

    // GET: /Employee
    public async Task<IActionResult> Index(int page = 1, CancellationToken cancellationToken = default)
    {
        var result = await _employeeService.GetPageAsync(page, PaginationViewModel.DefaultPageSize, cancellationToken);
        var model = new EmployeeListViewModel
        {
            Employees = result.Items.Select(e => new EmployeeListItemViewModel
            {
                Id = e.Id,
                SicilNo = e.SicilNo,
                FullName = e.FullName,
                Department = e.Department,
                HireDate = e.HireDate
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

    // GET: /Employee/Create
    public IActionResult Create()
    {
        var model = new EmployeeCreateViewModel();
        return View(model);
    }

    // POST: /Employee/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(EmployeeCreateViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var dto = new CreateEmployeeDto
        {
            SicilNo = model.SicilNo,
            FullName = model.FullName,
            Department = model.Department,
            HireDate = model.HireDate
        };

        var result = await _employeeService.CreateAsync(dto);
        if (!result.Success)
        {
            ModelState.AddModelError(nameof(model.SicilNo), result.ErrorMessage ?? "Personel eklenemedi.");
            return View(model);
        }

        TempData["SuccessMessage"] = $"{model.FullName} personeli başarıyla eklendi.";
        return RedirectToAction(nameof(Index));
    }

    // GET: /Employee/Edit/5
    public async Task<IActionResult> Edit(int id)
    {
        var employee = await _employeeService.GetByIdAsync(id);
        if (employee == null)
        {
            return NotFound();
        }

        var model = new EmployeeEditViewModel
        {
            Id = employee.Id,
            SicilNo = employee.SicilNo,
            FullName = employee.FullName,
            Department = employee.Department,
            HireDate = employee.HireDate
        };

        return View(model);
    }

    // POST: /Employee/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, EmployeeEditViewModel model)
    {
        if (id != model.Id)
        {
            return BadRequest();
        }

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var dto = new UpdateEmployeeDto
        {
            Id = model.Id,
            SicilNo = model.SicilNo,
            FullName = model.FullName,
            Department = model.Department,
            HireDate = model.HireDate
        };

        var result = await _employeeService.UpdateAsync(dto);
        if (!result.Success)
        {
            ModelState.AddModelError(nameof(model.SicilNo), result.ErrorMessage ?? "Personel güncellenemedi.");
            return View(model);
        }

        TempData["SuccessMessage"] = $"{model.FullName} personeli başarıyla güncellendi.";
        return RedirectToAction(nameof(Index));
    }

    // POST: /Employee/Delete/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id, int page = 1, CancellationToken cancellationToken = default)
    {
        var result = await _employeeService.DeleteAsync(id, cancellationToken);
        if (result.Success)
        {
            TempData["SuccessMessage"] = "Personel kaydı başarıyla silindi.";
        }
        else
        {
            TempData["ErrorMessage"] = result.ErrorMessage ?? "Personel silinemedi.";
        }

        return RedirectToAction(nameof(Index), new { page = Math.Max(1, page) });
    }
}
