using VeterinerSistemiOdevi.Models.DTOs;
using VeterinerSistemiOdevi.Models.Enums;

namespace VeterinerSistemiOdevi.Services.Interfaces
{
    public interface IRandevuService
    {
        Task<List<UygunSaatDto>> UygunSaatleriGetirAsync(int hizmetId, DateTime tarih);
        Task<IslemSonucu<RandevuDetayDto>> RandevuOlusturAsync(RandevuOlusturDto dto, string kullaniciId);
        Task<List<RandevuDetayDto>> KullaniciRandevulariniGetirAsync(string kullaniciId);
        Task<List<RandevuDetayDto>> VeterinerRandevulariniGetirAsync(int veterinerId);
        Task<List<RandevuDetayDto>> TumRandevulariGetirAsync();
        Task<RandevuDetayDto?> RandevuDetayGetirAsync(int randevuId, string kullaniciId, bool adminMi, int? veterinerId);
        Task<IslemSonucu<bool>> RandevuDurumGuncelleAsync(int randevuId, RandevuDurumu yeniDurum, string? muayeneNotu, bool adminMi, int? veterinerId);
        Task<IslemSonucu<bool>> RandevuIptalEtAsync(int randevuId, string kullaniciId, bool adminMi);
        Task<List<HizmetCiroRaporDto>> HizmetCiroRaporuGetirAsync();
    }
}