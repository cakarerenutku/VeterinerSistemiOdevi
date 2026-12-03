using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace VeterinerSistemiOdevi.Models.Entities
{
    public class EvcilHayvan
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Evcil hayvan adı zorunludur.")]
        [StringLength(100)]
        public string Ad { get; set; } = string.Empty;

        [Required(ErrorMessage = "Tür bilgisi zorunludur (Kedi, Köpek vb.).")]
        [StringLength(50)]
        public string Tur { get; set; } = string.Empty;

        [Required(ErrorMessage = "Irk bilgisi zorunludur.")]
        [StringLength(80)]
        public string Irk { get; set; } = string.Empty;

        [Required(ErrorMessage = "Doğum tarihi zorunludur.")]
        [DataType(DataType.Date)]
        public DateTime DogumTarihi { get; set; }

        [Required(ErrorMessage = "Kilo bilgisi zorunludur.")]
        [Column(TypeName = "decimal(5,2)")]
        [Range(0.05, 500, ErrorMessage = "Geçerli bir kilo giriniz.")]
        public decimal Kilo { get; set; }

        [StringLength(300)]
        public string? FotografYolu { get; set; }

        [Required]
        public string SahipId { get; set; } = string.Empty;
        public ApplicationUser? Sahip { get; set; }

        public ICollection<AsiKaydi> AsiKayitlari { get; set; } = new List<AsiKaydi>();
        public ICollection<Randevu> Randevular { get; set; } = new List<Randevu>();
    }
}