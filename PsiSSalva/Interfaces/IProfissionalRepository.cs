using PsiSSalva.Models;
using Microsoft.EntityFrameworkCore;
using PsiSSalva.Data;

namespace PsiSSalva.Interfaces
{
    public interface IProfissionalRepository
    {
        Task<IEnumerable<PerfilProfissional>> BuscarComFiltrosAsync(
            string? termo, decimal? valorMax, string? categoria, bool? online, bool? presencial, bool? casal);
        Task<PerfilProfissional?> ObterPorIdAsync(int id);
        Task<PerfilProfissional?> ObterPorUsuarioIdAsync(int usuarioId);
        Task AdicionarAsync(PerfilProfissional perfil);
        Task AtualizarAsync(PerfilProfissional perfil);
        Task RemoverAsync(PerfilProfissional perfil);
    }
}
