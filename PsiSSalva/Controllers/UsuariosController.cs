using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PsiSSalva.DTOs;
using PsiSSalva.Interfaces;

namespace PsiSSalva.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class UsuariosController : ControllerBase
    {
        private readonly IUsuarioRepository _usuarioRepo;

        public UsuariosController(IUsuarioRepository usuarioRepo)
        {
            _usuarioRepo = usuarioRepo;
        }

        [HttpGet]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> ListarTodos()
        {
            var usuarios = await _usuarioRepo.ListarTodosAsync();
            return Ok(usuarios.Select(u => new { u.Id, u.Nome, u.Email, u.Telefone, u.Role }));
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> AtualizarUsuario(int id, [FromBody] AtualizarUsuarioDTO dto)
        {
            var usuarioLogadoId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var isAdmin = User.IsInRole("Admin");

            if (!isAdmin && usuarioLogadoId != id)
                return Forbid();

            var usuario = await _usuarioRepo.ObterPorIdAsync(id);
            if (usuario == null) return NotFound();

            if (!string.IsNullOrWhiteSpace(dto.Nome)) usuario.Nome = dto.Nome;
            if (!string.IsNullOrWhiteSpace(dto.Email)) usuario.Email = dto.Email;
            if (!string.IsNullOrWhiteSpace(dto.Telefone)) usuario.Telefone = dto.Telefone;
            if (!string.IsNullOrWhiteSpace(dto.NovaSenha))
            {
                var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(dto.NovaSenha));
                usuario.SenhaHash = Convert.ToBase64String(bytes);
            }

            await _usuarioRepo.AtualizarAsync(usuario);
            return Ok(new { mensagem = "Usuário atualizado com sucesso." });
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeletarUsuario(int id)
        {
            var usuario = await _usuarioRepo.ObterPorIdAsync(id);
            if (usuario == null) return NotFound();
            await _usuarioRepo.RemoverAsync(usuario);
            return NoContent();
        }
    }
}