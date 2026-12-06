using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using VeterinerSistemiOdevi.Data;
using VeterinerSistemiOdevi.Models.Entities;
using VeterinerSistemiOdevi.Models.ViewModels;
using VeterinerSistemiOdevi.Services.Interfaces;

namespace VeterinerSistemiOdevi.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly IKlinikService _klinikService;
        private readonly IRandevuService _randevuService;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ApplicationDbContext _context;

        public AdminController(
            IKlinikService klinikService,
            IRandevuService randevuService,
            UserManager<ApplicationUser> userManager,
            ApplicationDbContext context)
        {
            _klinikService = klinikService;
            _randevuService = randevuService;
            _userManager = userManager;
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var klinikler = await _klinikService.TumKlinikleriGetirAsync();
            var hizmetler = await _klinikService.TumHizmetleriGetirAsync();
            var veterinerler = await _klinikService.TumVeterinerleriGetirAsync();
            var randevular = await _randevuService.TumRandevulariGetirAsync();
            var ciroRaporu = await _randevuService.HizmetCiroRaporuGetirAsync();

            var vm = new AdminDashboardViewModel
            {
                KlinikSayisi = klinikler.Count,
                HizmetSayisi = hizmetler.Count,
                VeterinerSayisi = veterinerler.Count,
                RandevuSayisi = randevular.Count,
                HizmetCiroRaporu = ciroRaporu
            };

            return View(vm);
        }

        // ==================== KLİNİK İŞLEMLERİ ====================
        public async Task<IActionResult> Klinikler()
        {
            var klinikler = await _klinikService.TumKlinikleriGetirAsync();
            return View(klinikler);
        }

        [HttpGet]
        public IActionResult KlinikEkle()
        {
            return View(new Klinik
            {
                AcilisSaati = new TimeSpan(9, 0, 0),
                KapanisSaati = new TimeSpan(18, 0, 0)
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> KlinikEkle(Klinik klinik)
        {
            if (!ModelState.IsValid)
                return View(klinik);

            await _klinikService.KlinikEkleAsync(klinik);
            TempData["Basari"] = "Klinik başarıyla eklendi.";
            return RedirectToAction(nameof(Klinikler));
        }

        [HttpGet]
        public async Task<IActionResult> KlinikDuzenle(int id)
        {
            var klinik = await _klinikService.KlinikGetirAsync(id);
            if (klinik == null) return NotFound();
            return View(klinik);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> KlinikDuzenle(Klinik klinik)
        {
            if (!ModelState.IsValid)
                return View(klinik);

            await _klinikService.KlinikGuncelleAsync(klinik);
            TempData["Basari"] = "Klinik bilgileri güncellendi.";
            return RedirectToAction(nameof(Klinikler));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> KlinikSil(int id)
        {
            await _klinikService.KlinikSilAsync(id);
            TempData["Basari"] = "Klinik silindi.";
            return RedirectToAction(nameof(Klinikler));
        }

        // ==================== HİZMET İŞLEMLERİ ====================
        public async Task<IActionResult> Hizmetler()
        {
            var hizmetler = await _klinikService.TumHizmetleriGetirAsync();
            return View(hizmetler);
        }

        [HttpGet]
        public async Task<IActionResult> HizmetEkle()
        {
            ViewBag.Klinikler = await _klinikService.TumKlinikleriGetirAsync();
            return View(new Hizmet { SureDakika = 30 });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> HizmetEkle(Hizmet hizmet)
        {
            ModelState.Remove("Klinik");
            if (!ModelState.IsValid)
            {
                ViewBag.Klinikler = await _klinikService.TumKlinikleriGetirAsync();
                return View(hizmet);
            }

            await _klinikService.HizmetEkleAsync(hizmet);
            TempData["Basari"] = "Hizmet başarıyla eklendi.";
            return RedirectToAction(nameof(Hizmetler));
        }

        [HttpGet]
        public async Task<IActionResult> HizmetDuzenle(int id)
        {
            var hizmet = await _klinikService.HizmetGetirAsync(id);
            if (hizmet == null) return NotFound();

            ViewBag.Klinikler = await _klinikService.TumKlinikleriGetirAsync();
            return View(hizmet);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> HizmetDuzenle(Hizmet hizmet)
        {
            ModelState.Remove("Klinik");
            if (!ModelState.IsValid)
            {
                ViewBag.Klinikler = await _klinikService.TumKlinikleriGetirAsync();
                return View(hizmet);
            }

            await _klinikService.HizmetGuncelleAsync(hizmet);
            TempData["Basari"] = "Hizmet güncellendi.";
            return RedirectToAction(nameof(Hizmetler));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> HizmetSil(int id)
        {
            await _klinikService.HizmetSilAsync(id);
            TempData["Basari"] = "Hizmet silindi.";
            return RedirectToAction(nameof(Hizmetler));
        }

        // ==================== VETERİNER & MÜSAİTLİK İŞLEMLERİ ====================
        public async Task<IActionResult> Veterinerler()
        {
            var veterinerler = await _klinikService.TumVeterinerleriGetirAsync();
            return View(veterinerler);
        }

        [HttpGet]
        public async Task<IActionResult> VeterinerEkle()
        {
            ViewBag.Klinikler = await _klinikService.TumKlinikleriGetirAsync();
            ViewBag.Hizmetler = await _klinikService.TumHizmetleriGetirAsync();
            return View(new VeterinerOlusturViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> VeterinerEkle(VeterinerOlusturViewModel model)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Klinikler = await _klinikService.TumKlinikleriGetirAsync();
                ViewBag.Hizmetler = await _klinikService.TumHizmetleriGetirAsync();
                return View(model);
            }

            var user = new ApplicationUser
            {
                UserName = model.Email,
                Email = model.Email,
                AdSoyad = model.AdSoyad,
                EmailConfirmed = true
            };

            var createResult = await _userManager.CreateAsync(user, model.Password);
            if (!createResult.Succeeded)
            {
                foreach (var err in createResult.Errors)
                    ModelState.AddModelError(string.Empty, err.Description);

                ViewBag.Klinikler = await _klinikService.TumKlinikleriGetirAsync();
                ViewBag.Hizmetler = await _klinikService.TumHizmetleriGetirAsync();
                return View(model);
            }

            await _userManager.AddToRoleAsync(user, "Veteriner");

            var veteriner = new Veteriner
            {
                ApplicationUserId = user.Id,
                KlinikId = model.KlinikId,
                UzmanlikAlani = model.UzmanlikAlani
            };

            _context.Veterinerler.Add(veteriner);
            await _context.SaveChangesAsync();

            if (model.SeciliHizmetIdleri.Any())
            {
                await _klinikService.VeterinerHizmetleriniGuncelleAsync(veteriner.Id, model.SeciliHizmetIdleri);
            }

            TempData["Basari"] = "Veteriner hekim hesabı ve profili oluşturuldu.";
            return RedirectToAction(nameof(VeterinerDetay), new { id = veteriner.Id });
        }

        [HttpGet]
        public async Task<IActionResult> VeterinerDetay(int id)
        {
            var veteriner = await _klinikService.VeterinerGetirAsync(id);
            if (veteriner == null) return NotFound();

            ViewBag.TumHizmetler = await _klinikService.TumHizmetleriGetirAsync();
            return View(veteriner);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> VeterinerHizmetGuncelle(int veterinerId, List<int> seciliHizmetIdleri)
        {
            await _klinikService.VeterinerHizmetleriniGuncelleAsync(veterinerId, seciliHizmetIdleri ?? new List<int>());
            TempData["Basari"] = "Hekimin verdiği hizmetler güncellendi.";
            return RedirectToAction(nameof(VeterinerDetay), new { id = veterinerId });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> MusaitlikEkle(int veterinerId, DayOfWeek gun, TimeSpan baslangicSaati, TimeSpan bitisSaati)
        {
            if (bitisSaati <= baslangicSaati)
            {
                TempData["Hata"] = "Bitiş saati başlangıç saatinden büyük olmalıdır.";
                return RedirectToAction(nameof(VeterinerDetay), new { id = veterinerId });
            }

            await _klinikService.MusaitlikEkleAsync(new VeterinerMusaitlik
            {
                VeterinerId = veterinerId,
                Gun = gun,
                BaslangicSaati = baslangicSaati,
                BitisSaati = bitisSaati
            });

            TempData["Basari"] = "Çalışma saati eklendi.";
            return RedirectToAction(nameof(VeterinerDetay), new { id = veterinerId });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> MusaitlikSil(int musaitlikId, int veterinerId)
        {
            await _klinikService.MusaitlikSilAsync(musaitlikId);
            TempData["Basari"] = "Çalışma saati silindi.";
            return RedirectToAction(nameof(VeterinerDetay), new { id = veterinerId });
        }
    }
}
