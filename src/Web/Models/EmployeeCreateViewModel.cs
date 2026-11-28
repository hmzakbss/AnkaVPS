using System.ComponentModel.DataAnnotations;
using AnkaVPS.Domain.Enums;

namespace AnkaVPS.Web.Models;

/// <summary>
/// Yeni personel ekleme formunun veri ve doğrulama modeli.
/// </summary>
public class EmployeeCreateViewModel
{
    [Required(ErrorMessage = "Sicil No zorunludur.")]
    [Display(Name = "Sicil No")]
    [StringLength(50, ErrorMessage = "Sicil No en fazla 50 karakter olabilir.")]
    public string SicilNo { get; set; } = string.Empty;

    [Required(ErrorMessage = "Ad Soyad zorunludur.")]
    [Display(Name = "Ad Soyad")]
    [StringLength(100, ErrorMessage = "Ad Soyad en fazla 100 karakter olabilir.")]
    public string FullName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Bölüm seçimi zorunludur.")]
    [Display(Name = "Bölüm")]
    public Department Department { get; set; }

    [Required(ErrorMessage = "İşe giriş tarihi zorunludur.")]
    [Display(Name = "İşe Giriş Tarihi")]
    [DataType(DataType.Date)]
    public DateOnly HireDate { get; set; } = DateOnly.FromDateTime(DateTime.Today);
}
