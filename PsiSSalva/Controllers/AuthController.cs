using Microsoft.AspNetCore.Mvc;
using PsiSSalva.DTOs;
using PsiSSalva.Services;

namespace PsiSSalva.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        // Injeta APENAS o Service, mantendo responsabilidade única
        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        [HttpPost("registrar")]
        public async Task<IActionResult> Registrar([FromBody] RegistroUsuarioDTO dto)
        {
            var resultado = await _authService.RegistrarAsync(dto);
            if (!resultado.Sucesso) return BadRequest(new { erro = resultado.Mensagem });
            return Ok(new { mensagem = resultado.Mensagem });
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDTO dto)
        {
            var token = await _authService.LoginAsync(dto);
            if (token == null) return Unauthorized(new { erro = "Credenciais inválidas." });
            return Ok(new { token });
        }
    }
}