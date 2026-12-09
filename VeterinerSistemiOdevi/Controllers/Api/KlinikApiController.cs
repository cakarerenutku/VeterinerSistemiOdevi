using Microsoft.AspNetCore.Mvc;
using VeterinerSistemiOdevi.Models.DTOs;
using VeterinerSistemiOdevi.Services.Interfaces;

namespace VeterinerSistemiOdevi.Controllers.Api
{
    [Route("api/klinik")]
    [ApiController]
    public class KlinikApiController : ControllerBase
    {
        private readonly IKlinikService _klinikService;
        private readonly IRandevuService _randevuService;

        public KlinikApiController(IKlinikService klinikService, IRandevuService randevuService)
        {
            _klinikService = klinikService;
            _randevuService = randevuService;
        }

        // GET: api/klinik/klinikler
        [HttpGet("klinikler")]
        public async Task<ActionResult<List<KlinikApiDto>>> KlinikleriGetir()
        {
            var klinikler = await _klinikService.TumKlinikleriGetirAsync();
            var dtoListesi = klinikler.Select(k => new KlinikApiDto
            {
                Id = k.Id,
                Ad = k.Ad,
                Adres = k.Adres,
                Telefon = k.Telefon,
                AcilisSaati = k.AcilisSaati.ToString(@"hh\:mm"),
                KapanisSaati = k.KapanisSaati.ToString(@"hh\:mm")
            }).ToList();

            return Ok(dtoListesi);
        }

        // GET: api/klinik/hizmetler?klinikId=1&maxUcret=1000
        [HttpGet("hizmetler")]
        public async Task<ActionResult<List<HizmetApiDto>>> HizmetleriGetir([FromQuery] int? klinikId, [FromQuery] decimal? maxUcret)
        {
            var hizmetler = await _klinikService.TumHizmetleriGetirAsync();

            var sorgu = hizmetler.AsEnumerable();
            if (klinikId.HasValue)
                sorgu = sorgu.Where(h => h.KlinikId == klinikId.Value);

            if (maxUcret.HasValue)
                sorgu = sorgu.Where(h => h.Ucret <= maxUcret.Value);

            var sonuc = sorgu.Select(h => new HizmetApiDto
            {
                Id = h.Id,
                Ad = h.Ad,
                KlinikAdi = h.Klinik?.Ad ?? "Belirtilmemiş",
                SureDakika = h.SureDakika,
                Ucret = h.Ucret
            }).ToList();

            return Ok(sonuc);
        }

        // GET: api/klinik/veterinerler?uzmanlik=cerrahi&hizmet=muayene
        [HttpGet("veterinerler")]
        public async Task<ActionResult<List<VeterinerDto>>> VeterinerleriGetir([FromQuery] string? uzmanlik, [FromQuery] string? hizmet)
        {
            var veterinerler = await _klinikService.TumVeterinerleriGetirAsync();
            var sorgu = veterinerler.AsEnumerable();

            if (!string.IsNullOrWhiteSpace(uzmanlik))
                sorgu = sorgu.Where(v => v.UzmanlikAlani.Contains(uzmanlik.Trim(), StringComparison.OrdinalIgnoreCase));

            if (!string.IsNullOrWhiteSpace(hizmet))
                sorgu = sorgu.Where(v => v.VerdigiHizmetler.Any(vh => vh.Contains(hizmet.Trim(), StringComparison.OrdinalIgnoreCase)));

            return Ok(sorgu.ToList());
        }

        // GET: api/klinik/uygun-saatler?hizmetId=1&tarih=2026-12-10
        [HttpGet("uygun-saatler")]
        public async Task<ActionResult<List<UygunSaatDto>>> UygunSaatleriGetir([FromQuery] int hizmetId, [FromQuery] DateTime? tarih)
        {
            if (hizmetId <= 0)
                return BadRequest(new { mesaj = "Geçerli bir hizmetId parametresi gereklidir." });

            var hedefTarih = (tarih ?? DateTime.Today.AddDays(1)).Date;
            var uygunSaatler = await _randevuService.UygunSaatleriGetirAsync(hizmetId, hedefTarih);
            return Ok(uygunSaatler);
        }
    }
}
