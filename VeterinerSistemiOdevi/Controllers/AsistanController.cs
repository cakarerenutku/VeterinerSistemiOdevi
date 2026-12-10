using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VeterinerSistemiOdevi.Services.Interfaces;

namespace VeterinerSistemiOdevi.Controllers
{
    [Authorize]
    public class AsistanController : Controller
    {
        private readonly IEvcilHayvanService _evcilHayvanService;
        private readonly IKlinikService _klinikService;
        private readonly IMcpToolService _mcpToolService;

        public AsistanController(
            IEvcilHayvanService evcilHayvanService,
            IKlinikService klinikService,
            IMcpToolService mcpToolService)
        {
            _evcilHayvanService = evcilHayvanService;
            _klinikService = klinikService;
            _mcpToolService = mcpToolService;
        }

        public async Task<IActionResult> Index()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;
            var hayvanlar = await _evcilHayvanService.KullanicininHayvanlariniGetirAsync(userId);
            var hizmetler = await _klinikService.TumHizmetleriGetirAsync();

            ViewBag.IlkHayvanAdi = hayvanlar.FirstOrDefault()?.Ad ?? "Pamuk";
            ViewBag.IlkHizmetAdi = hizmetler.FirstOrDefault()?.Ad ?? "genel muayene";
            ViewBag.McpAraclari = _mcpToolService.AracTanimlariniGetir();

            return View();
        }
    }
}
