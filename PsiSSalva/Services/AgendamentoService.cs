using PsiSSalva.DTOs;
using PsiSSalva.Interfaces;
using PsiSSalva.Models;

namespace PsiSSalva.Services
{
    public class AgendamentoService : IAgendamentoService
    {
        private readonly IAgendamentoRepository _agendamentoRepo;
        private readonly IProfissionalRepository _profRepo;

        public AgendamentoService(IAgendamentoRepository agendamentoRepo, IProfissionalRepository profRepo)
        {
            _agendamentoRepo = agendamentoRepo;
            _profRepo = profRepo;
        }

        public async Task<(bool Sucesso, string Mensagem)> CriarAsync(int clienteId, AgendamentoDTO dto)
        {
            var prof = await _profRepo.ObterPorIdAsync(dto.ProfissionalId);
            if (prof == null) return (false, "Profissional não encontrado.");

            if (prof.UsuarioId == clienteId)
                return (false, "Você não pode agendar uma consulta com o próprio consultório.");

            if (dto.TipoSessao == "Casal" && !prof.TerapiaCasal)
                return (false, "Este profissional não atende terapia de casal.");

            var agendamento = new Agendamento
            {
                ClienteId = clienteId,
                ProfissionalId = dto.ProfissionalId,
                DataHora = dto.DataHora,
                Modalidade = dto.Modalidade,
                TipoSessao = dto.TipoSessao,
                Observacoes = dto.Observacoes,
                Status = "Pendente"
            };

            await _agendamentoRepo.AdicionarAsync(agendamento);
            return (true, "Agendamento solicitado com sucesso.");
        }

        public async Task<IEnumerable<object>> ListarMeusAgendamentosAsync(int usuarioId, string role)
        {
            IEnumerable<Agendamento> lista;
            if (role == "Admin")
                lista = await _agendamentoRepo.ListarTodosAsync();
            else
                lista = await _agendamentoRepo.ListarPorClienteAsync(usuarioId);

            return lista.Select(a => new
            {
                a.Id,
                a.DataHora,
                a.Modalidade,
                a.TipoSessao,
                a.Status,
                a.Observacoes,
                Cliente = a.Cliente?.Nome,
                Profissional = a.Profissional?.Usuario?.Nome,
                Valor = a.Profissional?.ValorSessao,
                TelefoneCliente = a.Cliente?.Telefone
            });
        }

        public async Task<IEnumerable<object>> ListarRecebidosProfissionalAsync(int usuarioId)
        {
            var perfil = await _profRepo.ObterPorUsuarioIdAsync(usuarioId);
            if (perfil == null) return Enumerable.Empty<object>();

            var lista = await _agendamentoRepo.ListarPorProfissionalAsync(perfil.Id);

            return lista.Select(a => new
            {
                a.Id,
                a.DataHora,
                a.Modalidade,
                a.TipoSessao,
                a.Status,
                a.Observacoes,
                Cliente = a.Cliente?.Nome,
                Profissional = a.Profissional?.Usuario?.Nome,
                Valor = a.Profissional?.ValorSessao,
                TelefoneCliente = a.Cliente?.Telefone
            });
        }

        public async Task<bool> AlterarStatusAsync(int agendamentoId, string novoStatus, int usuarioId, string role)
        {
            var agendamento = await _agendamentoRepo.ObterPorIdAsync(agendamentoId);
            if (agendamento == null) return false;

            if (role != "Admin" && agendamento.Profissional?.UsuarioId != usuarioId)
                return false;

            agendamento.Status = novoStatus;
            await _agendamentoRepo.AtualizarAsync(agendamento);
            return true;
        }
    }
}