using AnkaVPS.Domain.Enums;

namespace AnkaVPS.Web.Models;

/// <summary>
/// Personel listeleme ekranında her bir personelin satır verisini taşır.
/// </summary>
public class EmployeeListItemViewModel
{
    public int Id { get; set; }
    public string SicilNo { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public Department Department { get; set; }
    public DateOnly HireDate { get; set; }
}

/// <summary>
/// Personel listeleme sayfasının ana görünüm modeli.
/// </summary>
public class EmployeeListViewModel
{
    public IReadOnlyList<EmployeeListItemViewModel> Employees { get; set; } = new List<EmployeeListItemViewModel>();
    public string? SuccessMessage { get; set; }
    public string? ErrorMessage { get; set; }
    public PaginationViewModel Pagination { get; set; } = new();
}
