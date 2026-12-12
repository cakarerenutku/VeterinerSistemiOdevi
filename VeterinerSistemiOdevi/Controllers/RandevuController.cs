using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VeterinerSistemiOdevi.Models.DTOs;
using VeterinerSistemiOdevi.Services.Interfaces;

namespace VeterinerSistemiOdevi.Controllers
{
    [Authorize(Roles = "Uye,Admin")]
    public class RandevuController : Controller
    {
        private readonly IRandevuService _randevuService;
        private readonly IEvcilHayvanService _evcilHayvanService;
        private readonly IKlinikService _klinikService;

        public RandevuController(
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

        public async Task<IActionResult> Index()
        {
            var randevular = User.IsInRole("Admin")
                ? await _randevuService.TumRandevulariGetirAsync()
                : await _randevuService.KullaniciRandevulariniGetirAsync(KullaniciIdGetir());

            return View(randevular);
        }

        [HttpGet]
        public async Task<IActionResult> Olustur(int? hizmetId, DateTime? tarih)
        {
            var kullaniciId = KullaniciIdGetir();
            var hayvanlar = await _evcilHayvanService.KullanicininHayvanlariniGetirAsync(kullaniciId);
            var hizmetler = await _klinikService.TumHizmetleriGetirAsync();

            var seciliTarih = (tarih ?? DateTime.Today.AddDays(1)).Date;
            var seciliHizmetId = hizmetId ?? (hizmetler.FirstOrDefault()?.Id ?? 0);

            var uygunSaatler = seciliHizmetId > 0
                ? await _randevuService.UygunSaatleriGetirAsync(seciliHizmetId, seciliTarih)
                : new List<UygunSaatDto>();

            ViewBag.Hayvanlar = hayvanlar;
            ViewBag.Hizmetler = hizmetler;
            ViewBag.SeciliHizmetId = seciliHizmetId;
            ViewBag.SeciliTarih = seciliTarih.ToString("yyyy-MM-dd");

            return View(uygunSaatler);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Olustur(int evcilHayvanId, int veterinerId, int hizmetId, DateTime tarih, string baslangicSaati)
        {
            if (evcilHayvanId <= 0)
            {
                TempData["Hata"] = "Randevu alabilmek için önce bir evcil hayvan seçmelisiniz.";
                return RedirectToAction(nameof(Olustur), new { hizmetId, tarih = tarih.ToString("yyyy-MM-dd") });
            }

            if (!TimeSpan.TryParse(baslangicSaati, out var saat))
            {
                TempData["Hata"] = "Geçersiz saat formatı seçildi.";
                return RedirectToAction(nameof(Olustur), new { hizmetId, tarih = tarih.ToString("yyyy-MM-dd") });
            }

            var dto = new RandevuOlusturDto
            {
                EvcilHayvanId = evcilHayvanId,
                VeterinerId = veterinerId,
                HizmetId = hizmetId,
                RandevuBaslangic = tarih.Date.Add(saat)
            };

            var sonuc = await _randevuService.RandevuOlusturAsync(dto, KullaniciIdGetir());
            if (!sonuc.Basarili)
            {
                TempData["Hata"] = sonuc.Mesaj;
                return RedirectToAction(nameof(Olustur), new { hizmetId, tarih = tarih.ToString("yyyy-MM-dd") });
            }

            TempData["Basari"] = sonuc.Mesaj;
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Detay(int id)
        {
            var detay = await _randevuService.RandevuDetayGetirAsync(
                id,
                KullaniciIdGetir(),
                User.IsInRole("Admin"),
                null);

            if (detay == null)
                return Forbid();

            return View(detay);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> IptalEt(int id)
        {
            var sonuc = await _randevuService.RandevuIptalEtAsync(
                id,
                KullaniciIdGetir(),
                User.IsInRole("Admin"));

            if (!sonuc.Basarili)
                TempData["Hata"] = sonuc.Mesaj;
            else
                TempData["Basari"] = sonuc.Mesaj;

            return RedirectToAction(nameof(Index));
        }
    }
}