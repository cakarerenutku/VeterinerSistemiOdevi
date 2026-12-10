using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VeterinerSistemiOdevi.Models.DTOs;
using VeterinerSistemiOdevi.Services.Interfaces;

namespace VeterinerSistemiOdevi.Controllers.Api
{
    [Route("api/mcp")]
    [ApiController]
    public class McpApiController : ControllerBase
    {
        private readonly IMcpToolService _mcpToolService;

        public McpApiController(IMcpToolService mcpToolService)
        {
            _mcpToolService = mcpToolService;
        }

        private string KullaniciIdGetir()
            => User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;

        // GET: api/mcp/tools (MCP Araç Şemalarını Listeler)
        [HttpGet("tools")]
        [AllowAnonymous]
        public ActionResult<List<McpAracTanimiDto>> AraclariListele()
        {
            return Ok(_mcpToolService.AracTanimlariniGetir());
        }

        // POST: api/mcp/execute (Doğrudan MCP Araç Çağrısı)
        [HttpPost("execute")]
        [Authorize]
        public async Task<ActionResult<IslemSonucu<object>>> AracCalistir([FromBody] McpCalistirIstekDto istek)
        {
            if (string.IsNullOrWhiteSpace(istek.ToolName))
                return BadRequest(IslemSonucu<object>.Hata("toolName alanı zorunludur."));

            bool yetkiliRol = User.IsInRole("Admin") || User.IsInRole("Veteriner");
            var sonuc = await _mcpToolService.AracCalistirAsync(
                istek.ToolName,
                istek.Arguments,
                KullaniciIdGetir(),
                yetkiliRol);

            if (!sonuc.Basarili)
                return BadRequest(sonuc);

            return Ok(sonuc);
        }

        // POST: api/mcp/chat (Doğal Dil AI Asistan + MCP Tool Orchestration)
        [HttpPost("chat")]
        [Authorize]
        public async Task<ActionResult<AsistanSohbetYanitDto>> SohbetEt([FromBody] AsistanSohbetIstekDto istek)
        {
            bool yetkiliRol = User.IsInRole("Admin") || User.IsInRole("Veteriner");
            var yanit = await _mcpToolService.MesajiIsleAsync(
                istek.Mesaj,
                KullaniciIdGetir(),
                yetkiliRol);

            return Ok(yanit);
        }
    }
}
