using AnkaVPS.Domain.Enums;

namespace AnkaVPS.Application.DTOs;

/// <summary>
/// Yeni personel oluşturma isteği için kullanılan DTO sınıfı.
/// </summary>
public class CreateEmployeeDto
{
    public string SicilNo { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public Department Department { get; set; }
    public DateOnly HireDate { get; set; }
}
