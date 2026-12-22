using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PsiSSalva.DTOs;
using PsiSSalva.Interfaces;
using System.Security.Claims;

namespace PsiSSalva.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class AgendamentosController : ControllerBase
    {
        private readonly IAgendamentoService _agendamentoService;

        public AgendamentosController(IAgendamentoService agendamentoService)
        {
            _agendamentoService = agendamentoService;
        }

        [Authorize(Roles = "Cliente,Profissional,Admin")]
        [HttpPost]
        public async Task<IActionResult> Agendar([FromBody] AgendamentoDTO dto)
        {
            var clienteId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var res = await _agendamentoService.CriarAsync(clienteId, dto);
            if (!res.Sucesso) return BadRequest(new { erro = res.Mensagem });
            return Ok(new { mensagem = res.Mensagem });
        }

        [HttpGet("meus")]
        public async Task<IActionResult> MeusAgendamentos()
        {
            var usuarioId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var role = User.FindFirstValue(ClaimTypes.Role)!;
            return Ok(await _agendamentoService.ListarMeusAgendamentosAsync(usuarioId, role));
        }

        [Authorize(Roles = "Profissional,Admin")]
        [HttpGet("recebidos")]
        public async Task<IActionResult> AgendamentosRecebidos()
        {
            var usuarioId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            return Ok(await _agendamentoService.ListarRecebidosProfissionalAsync(usuarioId));
        }

        [HttpPatch("{id}/status")]
        public async Task<IActionResult> AtualizarStatus(int id, [FromBody] string novoStatus)
        {
            var usuarioId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var role = User.FindFirstValue(ClaimTypes.Role)!;
            var ok = await _agendamentoService.AlterarStatusAsync(id, novoStatus, usuarioId, role);
            if (!ok) return Forbid();
            return Ok(new { mensagem = "Status atualizado." });
        }
    }
}