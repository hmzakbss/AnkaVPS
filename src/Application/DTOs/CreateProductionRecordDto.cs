using System.ComponentModel.DataAnnotations;
using AnkaVPS.Domain.Enums;

namespace AnkaVPS.Application.DTOs;

/// <summary>
/// Yeni günlük üretim kaydı oluşturmak için kullanılan veri aktarım nesnesi.
/// </summary>
public class CreateProductionRecordDto
{
    [Required(ErrorMessage = "Personel seçimi zorunludur.")]
    public int EmployeeId { get; set; }

    [Required(ErrorMessage = "Tarih alanı zorunludur.")]
    public DateOnly Date { get; set; }

    [Required(ErrorMessage = "Vardiya seçimi zorunludur.")]
    public Shift Shift { get; set; }

    [Range(0, int.MaxValue, ErrorMessage = "Üretilen adet negatif olamaz.")]
    public int ProducedQuantity { get; set; }

    [Range(0, int.MaxValue, ErrorMessage = "Hatalı adet negatif olamaz.")]
    public int DefectiveQuantity { get; set; }
}
