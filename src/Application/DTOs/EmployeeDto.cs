using AnkaVPS.Domain.Enums;

namespace AnkaVPS.Application.DTOs;

/// <summary>
/// Personel listeleme ve görüntüleme verilerini taşıyan DTO sınıfı.
/// </summary>
public class EmployeeDto
{
    public int Id { get; set; }
    public string SicilNo { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public Department Department { get; set; }
    public DateOnly HireDate { get; set; }
}
