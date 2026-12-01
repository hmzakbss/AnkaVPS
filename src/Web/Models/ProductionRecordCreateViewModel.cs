using System.ComponentModel.DataAnnotations;
using AnkaVPS.Domain.Enums;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace AnkaVPS.Web.Models;

/// <summary>
/// Günlük üretim kaydı ekleme formu için ViewModel sınıfı.
/// Doğrulama kurallarını ve seçim listelerini barındırır.
/// </summary>
public class ProductionRecordCreateViewModel : IValidatableObject
{
    public int? Id { get; set; }
    public int ReturnPage { get; set; } = 1;

    [Required(ErrorMessage = "Lütfen bir personel seçiniz.")]
    [Display(Name = "Personel")]
    public int? EmployeeId { get; set; }

    [Required(ErrorMessage = "Tarih alanı zorunludur.")]
    [DataType(DataType.Date)]
    [Display(Name = "Üretim Tarihi")]
    public DateOnly Date { get; set; } = DateOnly.FromDateTime(DateTime.Today);

    [Required(ErrorMessage = "Vardiya seçimi zorunludur.")]
    [Display(Name = "Vardiya")]
    public Shift Shift { get; set; } = Shift.Gunduz;

    [Required(ErrorMessage = "Üretilen adet alanı zorunludur.")]
    [Range(0, 100000, ErrorMessage = "Üretilen adet 0 veya daha büyük bir tam sayı olmalıdır.")]
    [Display(Name = "Üretilen Adet")]
    public int ProducedQuantity { get; set; }

    [Required(ErrorMessage = "Hatalı adet alanı zorunludur.")]
    [Range(0, 100000, ErrorMessage = "Hatalı adet 0 veya daha büyük bir tam sayı olmalıdır.")]
    [Display(Name = "Hatalı Adet")]
    public int DefectiveQuantity { get; set; }

    // Dropdown listeleri için seçenekler
    public List<SelectListItem> EmployeeList { get; set; } = new();

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (DefectiveQuantity > ProducedQuantity)
        {
            yield return new ValidationResult(
                "Hatalı adet, üretilen adetten büyük olamaz.",
                new[] { nameof(DefectiveQuantity) });
        }
    }
}
