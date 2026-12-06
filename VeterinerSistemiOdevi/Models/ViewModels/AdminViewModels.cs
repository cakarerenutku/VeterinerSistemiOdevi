using System.ComponentModel.DataAnnotations;
using VeterinerSistemiOdevi.Models.DTOs;

namespace VeterinerSistemiOdevi.Models.ViewModels
{
    public class AdminDashboardViewModel
    {
        public int KlinikSayisi { get; set; }
        public int HizmetSayisi { get; set; }
        public int VeterinerSayisi { get; set; }
        public int RandevuSayisi { get; set; }
        public List<HizmetCiroRaporDto> HizmetCiroRaporu { get; set; } = new();
    }

    public class VeterinerOlusturViewModel
    {
        [Required(ErrorMessage = "Hekim Adı Soyadı zorunludur.")]
        [Display(Name = "Ad Soyad")]
        public string AdSoyad { get; set; } = string.Empty;

        [Required(ErrorMessage = "E-posta adresi zorunludur.")]
        [EmailAddress(ErrorMessage = "Geçerli bir e-posta giriniz.")]
        [Display(Name = "E-posta")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Şifre zorunludur.")]
        [StringLength(100, MinimumLength = 3, ErrorMessage = "Şifre en az 3 karakter olmalıdır.")]
        [DataType(DataType.Password)]
        [Display(Name = "Giriş Şifresi")]
        public string Password { get; set; } = string.Empty;

        [Required(ErrorMessage = "Klinik seçimi zorunludur.")]
        [Display(Name = "Görev Yaptığı Klinik")]
        public int KlinikId { get; set; }

        [Required(ErrorMessage = "Uzmanlık alanı zorunludur.")]
        [Display(Name = "Uzmanlık Alanı")]
        public string UzmanlikAlani { get; set; } = string.Empty;

        [Display(Name = "Vereceği Hizmetler")]
        public List<int> SeciliHizmetIdleri { get; set; } = new();
    }

    public static class GunYardimcisi
    {
        public static string TurkceGunAdi(DayOfWeek gun) => gun switch
        {
            DayOfWeek.Monday => "Pazartesi",
            DayOfWeek.Tuesday => "Salı",
            DayOfWeek.Wednesday => "Çarşamba",
            DayOfWeek.Thursday => "Perşembe",
            DayOfWeek.Friday => "Cuma",
            DayOfWeek.Saturday => "Cumartesi",
            DayOfWeek.Sunday => "Pazar",
            _ => gun.ToString()
        };
    }
}
