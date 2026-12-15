using Microsoft.IdentityModel.Tokens;
using PsiSSalva.DTOs;
using PsiSSalva.Interfaces;
using PsiSSalva.Models;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace PsiSSalva.Services
{
    public class AuthService : IAuthService
    {
        private readonly IUsuarioRepository _usuarioRepo;
        private readonly IConfiguration _config;

        public AuthService(IUsuarioRepository usuarioRepo, IConfiguration config)
        {
            _usuarioRepo = usuarioRepo;
            _config = config;
        }

        public async Task<(bool Sucesso, string Mensagem)> RegistrarAsync(RegistroUsuarioDTO dto)
        {
            if (await _usuarioRepo.ObterPorEmailAsync(dto.Email) != null)
                return (false, "E-mail já cadastrado.");

            // Impede que alguém crie Admin via endpoint público
            var rolePermitida = dto.Role == "Profissional" ? "Profissional" : "Cliente";

            var usuario = new Usuario
            {
                Nome = dto.Nome,
                Email = dto.Email,
                Telefone = dto.Telefone,
                Role = rolePermitida,
                SenhaHash = GerarHash(dto.Senha)
            };

            await _usuarioRepo.AdicionarAsync(usuario);
            return (true, "Usuário cadastrado com sucesso.");
        }

        public async Task<string?> LoginAsync(LoginDTO dto)
        {
            var usuario = await _usuarioRepo.ObterPorEmailAsync(dto.Email);
            if (usuario == null || usuario.SenhaHash != GerarHash(dto.Senha))
                return null;

            return GerarTokenJwt(usuario);
        }

        private string GerarTokenJwt(Usuario usuario)
        {
            var key = Encoding.ASCII.GetBytes(_config["Jwt:Key"]!);
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, usuario.Id.ToString()),
                new Claim(ClaimTypes.Name, usuario.Nome),
                new Claim(ClaimTypes.Email, usuario.Email),
                new Claim(ClaimTypes.Role, usuario.Role)
            };

            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(claims),
                Expires = DateTime.UtcNow.AddHours(8),
                SigningCredentials = new SigningCredentials(
                    new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
            };

            var tokenHandler = new JwtSecurityTokenHandler();
            var token = tokenHandler.CreateToken(tokenDescriptor);
            return tokenHandler.WriteToken(token);
        }

        private static string GerarHash(string senha)
        {
            var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(senha));
            return Convert.ToBase64String(bytes);
        }
    }
}
