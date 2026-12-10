using VeterinerSistemiOdevi.Models.DTOs;

namespace VeterinerSistemiOdevi.Services.Interfaces
{
    public interface IMcpToolService
    {
        List<McpAracTanimiDto> AracTanimlariniGetir();
        Task<IslemSonucu<object>> AracCalistirAsync(string toolName, Dictionary<string, string>? arguments, string kullaniciId, bool adminVeyaVeterinerMi);
        Task<AsistanSohbetYanitDto> MesajiIsleAsync(string mesaj, string kullaniciId, bool adminVeyaVeterinerMi);
    }
}
