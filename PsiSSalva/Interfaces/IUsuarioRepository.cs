using Microsoft.EntityFrameworkCore;
using PsiSSalva.Data;
using PsiSSalva.Models;

namespace PsiSSalva.Interfaces
{
    public interface IUsuarioRepository
    {
        Task<Usuario?> ObterPorEmailAsync(string email);
        Task<Usuario?> ObterPorIdAsync(int id);
        Task<IEnumerable<Usuario>> ListarTodosAsync();
        Task AdicionarAsync(Usuario usuario);
        Task AtualizarAsync(Usuario usuario);
        Task RemoverAsync(Usuario usuario);
    }
}
