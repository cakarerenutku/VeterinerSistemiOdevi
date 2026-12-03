using System.ComponentModel.DataAnnotations;

namespace VeterinerSistemiOdevi.Models.Entities
{
    public class Klinik
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Klinik adı zorunludur.")]
        [StringLength(150)]
        public string Ad { get; set; } = string.Empty;

        [Required(ErrorMessage = "Adres bilgisi zorunludur.")]
        [StringLength(300)]
        public string Adres { get; set; } = string.Empty;

        [Required(ErrorMessage = "Telefon numarası zorunludur.")]
        [StringLength(20)]
        public string Telefon { get; set; } = string.Empty;

        [Required]
        public TimeSpan AcilisSaati { get; set; } = new TimeSpan(9, 0, 0);

        [Required]
        public TimeSpan KapanisSaati { get; set; } = new TimeSpan(18, 0, 0);

        public ICollection<Hizmet> Hizmetler { get; set; } = new List<Hizmet>();
        public ICollection<Veteriner> Veterinerler { get; set; } = new List<Veteriner>();
    }
}