using Microsoft.EntityFrameworkCore;
using PsiSSalva.Data;
using PsiSSalva.Interfaces;
using PsiSSalva.Models;

namespace PsiSSalva.Repository
{
    public class ProfissionalRepository : IProfissionalRepository
    {
        private readonly AppDbContext _context;
        public ProfissionalRepository(AppDbContext context) => _context = context;

        public async Task<IEnumerable<PerfilProfissional>> BuscarComFiltrosAsync(
            string? termo, decimal? valorMax, string? categoria, bool? online, bool? presencial, bool? casal)
        {
            var query = _context.PerfisProfissionais.Include(p => p.Usuario).AsQueryable();

            if (!string.IsNullOrWhiteSpace(termo))
            {
                termo = termo.ToLower();
                query = query.Where(p =>
                    p.Especialidade.ToLower().Contains(termo) ||
                    (p.Cidade != null && p.Cidade.ToLower().Contains(termo)) ||
                    (p.Usuario != null && p.Usuario.Nome.ToLower().Contains(termo)));
            }

            if (valorMax.HasValue)
                query = query.Where(p => p.ValorSessao <= valorMax.Value);

            if (!string.IsNullOrWhiteSpace(categoria))
                query = query.Where(p => p.Categoria.ToLower() == categoria.ToLower());

            if (online == true)
                query = query.Where(p => p.AtendimentoOnline);

            if (presencial == true)
                query = query.Where(p => p.AtendimentoPresencial);

            if (casal == true)
                query = query.Where(p => p.TerapiaCasal);

            // Ordena pelos mais baratos primeiro (foco em acessibilidade)
            return await query.OrderBy(p => p.ValorSessao).ToListAsync();
        }

        public async Task<PerfilProfissional?> ObterPorIdAsync(int id) =>
            await _context.PerfisProfissionais.Include(p => p.Usuario).FirstOrDefaultAsync(p => p.Id == id);

        public async Task<PerfilProfissional?> ObterPorUsuarioIdAsync(int usuarioId) =>
            await _context.PerfisProfissionais.FirstOrDefaultAsync(p => p.UsuarioId == usuarioId);

        public async Task AdicionarAsync(PerfilProfissional perfil)
        {
            _context.PerfisProfissionais.Add(perfil);
            await _context.SaveChangesAsync();
        }

        public async Task AtualizarAsync(PerfilProfissional perfil)
        {
            _context.PerfisProfissionais.Update(perfil);
            await _context.SaveChangesAsync();
        }

        public async Task RemoverAsync(PerfilProfissional perfil)
        {
            _context.PerfisProfissionais.Remove(perfil);
            await _context.SaveChangesAsync();
        }
    }
}
