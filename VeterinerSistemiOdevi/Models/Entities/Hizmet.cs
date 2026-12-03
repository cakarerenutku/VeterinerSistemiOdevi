using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace VeterinerSistemiOdevi.Models.Entities
{
    public class Hizmet
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Hizmet adı zorunludur.")]
        [StringLength(100)]
        public string Ad { get; set; } = string.Empty;

        [StringLength(500)]
        public string? Aciklama { get; set; }

        [Required(ErrorMessage = "Hizmet süresi zorunludur.")]
        [Range(5, 480, ErrorMessage = "Süre 5 ile 480 dakika arasında olmalıdır.")]
        public int SureDakika { get; set; }

        [Required(ErrorMessage = "Ücret bilgisi zorunludur.")]
        [Column(TypeName = "decimal(18,2)")]
        [Range(0, 100000, ErrorMessage = "Geçerli bir ücret giriniz.")]
        public decimal Ucret { get; set; }

        public int KlinikId { get; set; }
        public Klinik? Klinik { get; set; }

        public ICollection<VeterinerHizmet> VeterinerHizmetler { get; set; } = new List<VeterinerHizmet>();
        public ICollection<Randevu> Randevular { get; set; } = new List<Randevu>();
    }
}