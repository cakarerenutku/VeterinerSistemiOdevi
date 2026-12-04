using VeterinerSistemiOdevi.Models.DTOs;
using VeterinerSistemiOdevi.Models.Entities;

namespace VeterinerSistemiOdevi.Services.Interfaces
{
    public interface IEvcilHayvanService
    {
        Task<List<EvcilHayvan>> KullanicininHayvanlariniGetirAsync(string sahipId);
        Task<EvcilHayvan?> HayvanGetirAsync(int id, string kullaniciId, bool adminVeyaVeterinerMi = false);
        Task HayvanEkleAsync(EvcilHayvan hayvan);
        Task<bool> HayvanGuncelleAsync(EvcilHayvan hayvan, string sahipId, bool adminMi = false);
        Task<bool> HayvanSilAsync(int id, string sahipId, bool adminMi = false);

        // Aşı Takvimi (MVC, REST API ve MCP için ortak)
        Task<List<AsiTakvimiDto>> HayvanAsiTakvimiGetirAsync(int hayvanId, string kullaniciId, bool adminVeyaVeterinerMi = false);
        Task<List<AsiTakvimiDto>> IsimleAsiTakvimiGetirAsync(string hayvanAdi, string sahipId);
        Task<IslemSonucu<AsiKaydi>> AsiKaydiEkleAsync(AsiKaydi asi, string kullaniciId, bool adminVeyaVeterinerMi = false);
        Task<bool> AsiKaydiSilAsync(int asiId, string kullaniciId, bool adminVeyaVeterinerMi = false);
    }
}