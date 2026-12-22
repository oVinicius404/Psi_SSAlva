using Microsoft.EntityFrameworkCore;
using PsiSSalva.Data;
using PsiSSalva.Interfaces;
using PsiSSalva.Models;

namespace PsiSSalva.Repository
{
    public class AgendamentoRepository : IAgendamentoRepository
    {
        private readonly AppDbContext _context;
        public AgendamentoRepository(AppDbContext context) => _context = context;

        public async Task<IEnumerable<Agendamento>> ListarTodosAsync() =>
            await _context.Agendamentos.Include(a => a.Cliente).Include(a => a.Profissional).ThenInclude(p => p!.Usuario).ToListAsync();

        public async Task<IEnumerable<Agendamento>> ListarPorClienteAsync(int clienteId) =>
            await _context.Agendamentos.Include(a => a.Cliente).Include(a => a.Profissional).ThenInclude(p => p!.Usuario)
                .Where(a => a.ClienteId == clienteId).ToListAsync();

        public async Task<IEnumerable<Agendamento>> ListarPorProfissionalAsync(int profissionalId) =>
            await _context.Agendamentos.Include(a => a.Cliente).Include(a => a.Profissional).ThenInclude(p => p!.Usuario)
                .Where(a => a.ProfissionalId == profissionalId).ToListAsync();

        public async Task<Agendamento?> ObterPorIdAsync(int id) =>
            await _context.Agendamentos.Include(a => a.Profissional).FirstOrDefaultAsync(a => a.Id == id);

        public async Task AdicionarAsync(Agendamento agendamento)
        {
            _context.Agendamentos.Add(agendamento);
            await _context.SaveChangesAsync();
        }

        public async Task AtualizarAsync(Agendamento agendamento)
        {
            _context.Agendamentos.Update(agendamento);
            await _context.SaveChangesAsync();
        }
    }
}