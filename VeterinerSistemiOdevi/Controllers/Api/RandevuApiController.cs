using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VeterinerSistemiOdevi.Models.DTOs;
using VeterinerSistemiOdevi.Models.Enums;
using VeterinerSistemiOdevi.Services.Interfaces;

namespace VeterinerSistemiOdevi.Controllers.Api
{
    [Route("api/randevu")]
    [ApiController]
    [Authorize]
    public class RandevuApiController : ControllerBase
    {
        private readonly IRandevuService _randevuService;
        private readonly IEvcilHayvanService _evcilHayvanService;
        private readonly IKlinikService _klinikService;

        public RandevuApiController(
            IRandevuService randevuService,
            IEvcilHayvanService evcilHayvanService,
            IKlinikService klinikService)
        {
            _randevuService = randevuService;
            _evcilHayvanService = evcilHayvanService;
            _klinikService = klinikService;
        }

        private string KullaniciIdGetir()
            => User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;

        // GET: api/randevu/benim?durum=Onaylandi
        [HttpGet("benim")]
        public async Task<ActionResult<List<RandevuDetayDto>>> RandevularimiGetir([FromQuery] RandevuDurumu? durum)
        {
            List<RandevuDetayDto> liste;

            if (User.IsInRole("Admin"))
            {
                liste = await _randevuService.TumRandevulariGetirAsync();
            }
            else if (User.IsInRole("Veteriner"))
            {
                var vet = await _klinikService.KullaniciIdIleVeterinerGetirAsync(KullaniciIdGetir());
                if (vet == null)
                    return NotFound(new { mesaj = "Veteriner profili bulunamadı." });

                liste = await _randevuService.VeterinerRandevulariniGetirAsync(vet.Id);
            }
            else
            {
                liste = await _randevuService.KullaniciRandevulariniGetirAsync(KullaniciIdGetir());
            }

            if (durum.HasValue)
                liste = liste.Where(r => r.Durum == durum.Value).ToList();

            return Ok(liste);
        }

        // POST: api/randevu
        [HttpPost]
        [Authorize(Roles = "Uye,Admin")]
        public async Task<ActionResult<IslemSonucu<RandevuDetayDto>>> RandevuOlustur([FromBody] RandevuOlusturDto dto)
        {
            var sonuc = await _randevuService.RandevuOlusturAsync(dto, KullaniciIdGetir());
            if (!sonuc.Basarili)
                return BadRequest(sonuc);

            return CreatedAtAction(nameof(RandevularimiGetir), sonuc);
        }

        // GET: api/randevu/hayvanlarim
        [HttpGet("hayvanlarim")]
        [Authorize(Roles = "Uye,Admin")]
        public async Task<ActionResult<List<EvcilHayvanApiDto>>> HayvanlarimiGetir()
        {
            var hayvanlar = await _evcilHayvanService.KullanicininHayvanlariniGetirAsync(KullaniciIdGetir());
            var dtoListesi = hayvanlar.Select(h => new EvcilHayvanApiDto
            {
                Id = h.Id,
                Ad = h.Ad,
                Tur = h.Tur,
                Irk = h.Irk,
                DogumTarihi = h.DogumTarihi,
                Kilo = h.Kilo,
                KayitliAsiSayisi = h.AsiKayitlari.Count
            }).ToList();

            return Ok(dtoListesi);
        }

        // GET: api/randevu/asi-takvimi/1
        [HttpGet("asi-takvimi/{hayvanId:int}")]
        public async Task<ActionResult<List<AsiTakvimiDto>>> AsiTakvimiGetir(int hayvanId)
        {
            bool yetkiliRol = User.IsInRole("Admin") || User.IsInRole("Veteriner");
            var hayvan = await _evcilHayvanService.HayvanGetirAsync(hayvanId, KullaniciIdGetir(), yetkiliRol);
            if (hayvan == null)
                return Forbid();

            var takvim = await _evcilHayvanService.HayvanAsiTakvimiGetirAsync(hayvanId, KullaniciIdGetir(), yetkiliRol);
            return Ok(takvim);
        }
    }
}
