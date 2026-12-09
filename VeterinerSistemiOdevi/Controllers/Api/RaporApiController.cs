using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VeterinerSistemiOdevi.Services.Interfaces;

namespace VeterinerSistemiOdevi.Controllers.Api
{
    [Route("api/rapor")]
    [ApiController]
    [Authorize(Roles = "Admin")]
    public class RaporApiController : ControllerBase
    {
        private readonly IRandevuService _randevuService;

        public RaporApiController(IRandevuService randevuService)
        {
            _randevuService = randevuService;
        }

        // GET: api/rapor/hizmet-ciro
        [HttpGet("hizmet-ciro")]
        public async Task<IActionResult> HizmetCiroRaporu()
        {
            var rapor = await _randevuService.HizmetCiroRaporuGetirAsync();
            return Ok(new
            {
                RaporTarihi = DateTime.Now,
                ToplamOnayliRandevu = rapor.Sum(x => x.ToplamRandevuSayisi),
                GenelToplamCiro = rapor.Sum(x => x.ToplamCiro),
                HizmetDagilimi = rapor
            });
        }
    }
}
