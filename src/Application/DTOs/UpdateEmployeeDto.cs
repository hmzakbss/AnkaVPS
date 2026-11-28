using AnkaVPS.Domain.Enums;

namespace AnkaVPS.Application.DTOs;

/// <summary>
/// Mevcut personeli güncelleme isteği için kullanılan DTO sınıfı.
/// </summary>
public class UpdateEmployeeDto
{
    public int Id { get; set; }
    public string SicilNo { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public Department Department { get; set; }
    public DateOnly HireDate { get; set; }
}
