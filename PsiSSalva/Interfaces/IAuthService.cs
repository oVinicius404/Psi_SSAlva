using Microsoft.IdentityModel.Tokens;
using PsiSSalva.DTOs;
using PsiSSalva.Models;
using PsiSSalva.Repository;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace PsiSSalva.Services
{
    public interface IAuthService
    {
        Task<string?> LoginAsync(LoginDTO dto);
        Task<(bool Sucesso, string Mensagem)> RegistrarAsync(RegistroUsuarioDTO dto);
    }
}
