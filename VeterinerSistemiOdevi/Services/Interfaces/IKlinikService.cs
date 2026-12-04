using VeterinerSistemiOdevi.Models.DTOs;
using VeterinerSistemiOdevi.Models.Entities;

namespace VeterinerSistemiOdevi.Services.Interfaces
{
    public interface IKlinikService
    {
        // Klinik
        Task<List<Klinik>> TumKlinikleriGetirAsync();
        Task<Klinik?> KlinikGetirAsync(int id);
        Task KlinikEkleAsync(Klinik klinik);
        Task KlinikGuncelleAsync(Klinik klinik);
        Task KlinikSilAsync(int id);

        // Hizmet
        Task<List<Hizmet>> TumHizmetleriGetirAsync();
        Task<Hizmet?> HizmetGetirAsync(int id);
        Task HizmetEkleAsync(Hizmet hizmet);
        Task HizmetGuncelleAsync(Hizmet hizmet);
        Task HizmetSilAsync(int id);

        // Veteriner ve Müsaitlik
        Task<List<VeterinerDto>> TumVeterinerleriGetirAsync();
        Task<Veteriner?> VeterinerGetirAsync(int id);
        Task<Veteriner?> KullaniciIdIleVeterinerGetirAsync(string userId);
        Task VeterinerHizmetleriniGuncelleAsync(int veterinerId, List<int> hizmetIdleri);
        Task MusaitlikEkleAsync(VeterinerMusaitlik musaitlik);
        Task MusaitlikSilAsync(int musaitlikId);
    }
}