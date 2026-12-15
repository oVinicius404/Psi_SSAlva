using PsiSSalva.DTOs;

namespace PsiSSalva.Interfaces
{
    public interface IProfissionalService
    {
        Task<IEnumerable<object>> BuscarAsync(string? termo, decimal? valorMax, string? categoria, bool? online, bool? presencial, bool? casal);
        Task<(bool Sucesso, string Mensagem)> SalvarPerfilAsync(int usuarioId, ProfissionalDTO dto);
        Task<bool> ExcluirPerfilAsync(int perfilId, int usuarioId, bool isAdmin);
    }
}
