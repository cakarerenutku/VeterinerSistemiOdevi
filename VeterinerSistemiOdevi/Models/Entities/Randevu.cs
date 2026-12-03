using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using VeterinerSistemiOdevi.Models.Enums;

namespace VeterinerSistemiOdevi.Models.Entities
{
    public class Randevu
    {
        public int Id { get; set; }

        [Required]
        public DateTime RandevuBaslangic { get; set; }

        [Required]
        public int SureDakika { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal Ucret { get; set; }

        public RandevuDurumu Durum { get; set; } = RandevuDurumu.Bekliyor;

        [StringLength(1000)]
        public string? MuayeneNotu { get; set; }

        public DateTime OlusturulmaTarihi { get; set; } = DateTime.UtcNow;

        public int EvcilHayvanId { get; set; }
        public EvcilHayvan? EvcilHayvan { get; set; }

        public int VeterinerId { get; set; }
        public Veteriner? Veteriner { get; set; }

        public int HizmetId { get; set; }
        public Hizmet? Hizmet { get; set; }

        [Required]
        public string SahipId { get; set; } = string.Empty;
        public ApplicationUser? Sahip { get; set; }
    }
}