using PsiSSalva.DTOs;

namespace PsiSSalva.Interfaces
{
    public interface IAgendamentoService
    {
        Task<(bool Sucesso, string Mensagem)> CriarAsync(int clienteId, AgendamentoDTO dto);
        Task<IEnumerable<object>> ListarMeusAgendamentosAsync(int usuarioId, string role);
        Task<IEnumerable<object>> ListarRecebidosProfissionalAsync(int usuarioId);
        Task<bool> AlterarStatusAsync(int agendamentoId, string novoStatus, int usuarioId, string role);
    }
}