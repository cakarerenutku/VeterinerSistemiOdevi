using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VeterinerSistemiOdevi.Models.DTOs;
using VeterinerSistemiOdevi.Models.Enums;
using VeterinerSistemiOdevi.Services.Interfaces;

namespace VeterinerSistemiOdevi.Controllers
{
    [Authorize(Roles = "Veteriner,Admin")]
    public class VeterinerPanelController : Controller
    {
        private readonly IRandevuService _randevuService;
        private readonly IKlinikService _klinikService;

        public VeterinerPanelController(
            IRandevuService randevuService,
            IKlinikService klinikService)
        {
            _randevuService = randevuService;
            _klinikService = klinikService;
        }

        private string KullaniciIdGetir()
            => User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;

        public async Task<IActionResult> Index()
        {
            if (User.IsInRole("Admin"))
            {
                ViewBag.HekimAdi = "Yönetici Görünümü (Tüm Randevular)";
                var tumu = await _randevuService.TumRandevulariGetirAsync();
                return View(tumu);
            }

            var veteriner = await _klinikService.KullaniciIdIleVeterinerGetirAsync(KullaniciIdGetir());
            if (veteriner == null)
            {
                TempData["Hata"] = "Hesabınıza tanımlı bir veteriner hekim profili bulunamadı.";
                return View(new List<RandevuDetayDto>());
            }

            ViewBag.HekimAdi = $"{veteriner.ApplicationUser?.AdSoyad} ({veteriner.UzmanlikAlani})";
            var randevular = await _randevuService.VeterinerRandevulariniGetirAsync(veteriner.Id);
            return View(randevular);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DurumGuncelle(int randevuId, RandevuDurumu yeniDurum, string? muayeneNotu)
        {
            bool adminMi = User.IsInRole("Admin");
            int? veterinerId = null;

            if (!adminMi)
            {
                var veteriner = await _klinikService.KullaniciIdIleVeterinerGetirAsync(KullaniciIdGetir());
                veterinerId = veteriner?.Id;
            }

            var sonuc = await _randevuService.RandevuDurumGuncelleAsync(
                randevuId,
                yeniDurum,
                muayeneNotu,
                adminMi,
                veterinerId);

            if (!sonuc.Basarili)
                TempData["Hata"] = sonuc.Mesaj;
            else
                TempData["Basari"] = sonuc.Mesaj;

            return RedirectToAction(nameof(Index));
        }
    }
}
