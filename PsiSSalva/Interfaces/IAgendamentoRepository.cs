using Microsoft.EntityFrameworkCore;
using PsiSSalva.Data;
using PsiSSalva.Models;

namespace PsiSSalva.Interfaces
{
    public interface IAgendamentoRepository
    {
        Task<IEnumerable<Agendamento>> ListarTodosAsync();
        Task<IEnumerable<Agendamento>> ListarPorClienteAsync(int clienteId);
        Task<IEnumerable<Agendamento>> ListarPorProfissionalAsync(int profissionalId);
        Task<Agendamento?> ObterPorIdAsync(int id);
        Task AdicionarAsync(Agendamento agendamento);
        Task AtualizarAsync(Agendamento agendamento);
    }
}
