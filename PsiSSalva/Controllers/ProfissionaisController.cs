using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PsiSSalva.DTOs;
using PsiSSalva.Interfaces;
using System.Security.Claims;

namespace PsiSSalva.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProfissionaisController : ControllerBase
    {
        private readonly IProfissionalService _profService;

        public ProfissionaisController(IProfissionalService profService)
        {
            _profService = profService;
        }

        // Aberto para qualquer visitante pesquisar no mapa e filtrar valores
        [HttpGet]
        public async Task<IActionResult> Buscar(
            [FromQuery] string? termo,
            [FromQuery] decimal? valorMax,
            [FromQuery] string? categoria,
            [FromQuery] bool? online,
            [FromQuery] bool? presencial,
            [FromQuery] bool? casal)
        {
            var resultado = await _profService.BuscarAsync(termo, valorMax, categoria, online, presencial, casal);
            return Ok(resultado);
        }

        [Authorize(Roles = "Profissional,Admin")]
        [HttpPost("meu-perfil")]
        public async Task<IActionResult> SalvarPerfil([FromBody] ProfissionalDTO dto)
        {
            var usuarioId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var res = await _profService.SalvarPerfilAsync(usuarioId, dto);
            return Ok(new { mensagem = res.Mensagem });
        }

        [Authorize(Roles = "Profissional,Admin")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> Excluir(int id)
        {
            var usuarioId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var isAdmin = User.IsInRole("Admin");

            var apagou = await _profService.ExcluirPerfilAsync(id, usuarioId, isAdmin);
            if (!apagou) return Forbid();
            return NoContent();
        }
    }
}