using System.ComponentModel.DataAnnotations;

namespace VeterinerSistemiOdevi.Models.Entities
{
    public class Veteriner
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Uzmanlık alanı zorunludur.")]
        [StringLength(150)]
        public string UzmanlikAlani { get; set; } = string.Empty;

        [StringLength(500)]
        public string? Biyografi { get; set; }

        public int KlinikId { get; set; }
        public Klinik? Klinik { get; set; }

        [Required]
        public string ApplicationUserId { get; set; } = string.Empty;
        public ApplicationUser? ApplicationUser { get; set; }

        public ICollection<VeterinerHizmet> VeterinerHizmetler { get; set; } = new List<VeterinerHizmet>();
        public ICollection<VeterinerMusaitlik> Musaitlikler { get; set; } = new List<VeterinerMusaitlik>();
        public ICollection<Randevu> Randevular { get; set; } = new List<Randevu>();
    }
}