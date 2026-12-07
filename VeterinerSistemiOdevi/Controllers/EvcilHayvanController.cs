using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VeterinerSistemiOdevi.Models.Entities;
using VeterinerSistemiOdevi.Services.Interfaces;

namespace VeterinerSistemiOdevi.Controllers
{
    [Authorize]
    public class EvcilHayvanController : Controller
    {
        private readonly IEvcilHayvanService _evcilHayvanService;
        private readonly IWebHostEnvironment _env;

        public EvcilHayvanController(IEvcilHayvanService evcilHayvanService, IWebHostEnvironment env)
        {
            _evcilHayvanService = evcilHayvanService;
            _env = env;
        }

        private string KullaniciIdGetir()
            => User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;

        [Authorize(Roles = "Uye,Admin")]
        public async Task<IActionResult> Index()
        {
            var hayvanlar = await _evcilHayvanService.KullanicininHayvanlariniGetirAsync(KullaniciIdGetir());
            return View(hayvanlar);
        }

        [Authorize(Roles = "Uye,Admin")]
        [HttpGet]
        public IActionResult Ekle()
        {
            return View(new EvcilHayvan { DogumTarihi = DateTime.Today.AddYears(-1) });
        }

        [Authorize(Roles = "Uye,Admin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Ekle(EvcilHayvan hayvan, IFormFile? fotograf)
        {
            ModelState.Remove("SahipId");
            ModelState.Remove("Sahip");
            ModelState.Remove("AsiKayitlari");
            ModelState.Remove("Randevular");

            if (!ModelState.IsValid)
                return View(hayvan);

            // IDOR güvenliği: SahipId formdan değil, oturumdaki kullanıcıdan atanır
            hayvan.SahipId = KullaniciIdGetir();

            if (fotograf != null && fotograf.Length > 0)
            {
                var yol = await FotografKaydetAsync(fotograf);
                if (yol == null)
                {
                    ModelState.AddModelError(string.Empty, "Yalnızca .jpg, .jpeg, .png veya .webp formatında fotoğraf yükleyebilirsiniz.");
                    return View(hayvan);
                }
                hayvan.FotografYolu = yol;
            }

            await _evcilHayvanService.HayvanEkleAsync(hayvan);
            TempData["Basari"] = $"{hayvan.Ad} başarıyla kaydedildi.";
            return RedirectToAction(nameof(Index));
        }

        [Authorize(Roles = "Uye,Admin")]
        [HttpGet]
        public async Task<IActionResult> Duzenle(int id)
        {
            var hayvan = await _evcilHayvanService.HayvanGetirAsync(id, KullaniciIdGetir(), User.IsInRole("Admin"));
            if (hayvan == null)
                return Forbid();

            return View(hayvan);
        }

        [Authorize(Roles = "Uye,Admin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Duzenle(EvcilHayvan hayvan, IFormFile? fotograf)
        {
            ModelState.Remove("SahipId");
            ModelState.Remove("Sahip");
            ModelState.Remove("AsiKayitlari");
            ModelState.Remove("Randevular");

            if (!ModelState.IsValid)
                return View(hayvan);

            if (fotograf != null && fotograf.Length > 0)
            {
                var yol = await FotografKaydetAsync(fotograf);
                if (yol == null)
                {
                    ModelState.AddModelError(string.Empty, "Yalnızca .jpg, .jpeg, .png veya .webp formatında fotoğraf yükleyebilirsiniz.");
                    return View(hayvan);
                }
                hayvan.FotografYolu = yol;
            }

            var guncellendi = await _evcilHayvanService.HayvanGuncelleAsync(
                hayvan,
                KullaniciIdGetir(),
                User.IsInRole("Admin"));

            if (!guncellendi)
                return Forbid();

            TempData["Basari"] = "Evcil hayvan bilgileri güncellendi.";
            return RedirectToAction(nameof(Index));
        }

        [Authorize(Roles = "Uye,Admin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Sil(int id)
        {
            var silindi = await _evcilHayvanService.HayvanSilAsync(id, KullaniciIdGetir(), User.IsInRole("Admin"));
            if (!silindi)
                return Forbid();

            TempData["Basari"] = "Evcil hayvan kaydı silindi.";
            return RedirectToAction(nameof(Index));
        }

        [Authorize(Roles = "Uye,Admin,Veteriner")]
        [HttpGet]
        public async Task<IActionResult> Detay(int id)
        {
            bool yetkiliRol = User.IsInRole("Admin") || User.IsInRole("Veteriner");
            var kullaniciId = KullaniciIdGetir();

            var hayvan = await _evcilHayvanService.HayvanGetirAsync(id, kullaniciId, yetkiliRol);
            if (hayvan == null)
                return Forbid();

            ViewBag.AsiTakvimi = await _evcilHayvanService.HayvanAsiTakvimiGetirAsync(id, kullaniciId, yetkiliRol);
            return View(hayvan);
        }

        [Authorize(Roles = "Uye,Admin,Veteriner")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AsiEkle(int evcilHayvanId, string asiAdi, DateTime yapildigiTarih, DateTime? sonrakiDozTarihi)
        {
            if (string.IsNullOrWhiteSpace(asiAdi))
            {
                TempData["Hata"] = "Aşı adı boş bırakılamaz.";
                return RedirectToAction(nameof(Detay), new { id = evcilHayvanId });
            }

            bool yetkiliRol = User.IsInRole("Admin") || User.IsInRole("Veteriner");
            var sonuc = await _evcilHayvanService.AsiKaydiEkleAsync(
                new AsiKaydi
                {
                    EvcilHayvanId = evcilHayvanId,
                    AsiAdi = asiAdi.Trim(),
                    YapildigiTarih = yapildigiTarih,
                    SonrakiDozTarihi = sonrakiDozTarihi
                },
                KullaniciIdGetir(),
                yetkiliRol);

            if (!sonuc.Basarili)
            {
                TempData["Hata"] = sonuc.Mesaj;
                return RedirectToAction(nameof(Index));
            }

            TempData["Basari"] = sonuc.Mesaj;
            return RedirectToAction(nameof(Detay), new { id = evcilHayvanId });
        }

        [Authorize(Roles = "Uye,Admin,Veteriner")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AsiSil(int asiId, int evcilHayvanId)
        {
            bool yetkiliRol = User.IsInRole("Admin") || User.IsInRole("Veteriner");
            var silindi = await _evcilHayvanService.AsiKaydiSilAsync(asiId, KullaniciIdGetir(), yetkiliRol);
            if (!silindi)
                return Forbid();

            TempData["Basari"] = "Aşı kaydı silindi.";
            return RedirectToAction(nameof(Detay), new { id = evcilHayvanId });
        }

        private async Task<string?> FotografKaydetAsync(IFormFile dosya)
        {
            var izinliUzantilar = new[] { ".jpg", ".jpeg", ".png", ".webp" };
            var uzanti = Path.GetExtension(dosya.FileName).ToLowerInvariant();
            if (!izinliUzantilar.Contains(uzanti))
                return null;

            var klasor = Path.Combine(_env.WebRootPath, "uploads", "pets");
            Directory.CreateDirectory(klasor);

            var dosyaAdi = $"{Guid.NewGuid():N}{uzanti}";
            var tamYol = Path.Combine(klasor, dosyaAdi);

            using var stream = new FileStream(tamYol, FileMode.Create);
            await dosya.CopyToAsync(stream);

            return $"/uploads/pets/{dosyaAdi}";
        }
    }
}
