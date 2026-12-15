using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PsiSSalva.Interfaces;

namespace PsiSSalva.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Admin")]
    public class UsuariosController : ControllerBase
    {
        private readonly IUsuarioRepository _usuarioRepo;

        public UsuariosController(IUsuarioRepository usuarioRepo)
        {
            _usuarioRepo = usuarioRepo;
        }

        [HttpGet]
        public async Task<IActionResult> ListarTodos()
        {
            var usuarios = await _usuarioRepo.ListarTodosAsync();
            return Ok(usuarios.Select(u => new { u.Id, u.Nome, u.Email, u.Telefone, u.Role }));
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeletarUsuario(int id)
        {
            var usuario = await _usuarioRepo.ObterPorIdAsync(id);
            if (usuario == null) return NotFound();
            await _usuarioRepo.RemoverAsync(usuario);
            return NoContent();
        }
    }
}