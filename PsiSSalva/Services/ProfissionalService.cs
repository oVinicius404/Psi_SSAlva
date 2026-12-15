using PsiSSalva.DTOs;
using PsiSSalva.Interfaces;
using PsiSSalva.Models;

namespace PsiSSalva.Services
{
    public class ProfissionalService : IProfissionalService
    {
        private readonly IProfissionalRepository _profRepo;

        public ProfissionalService(IProfissionalRepository profRepo)
        {
            _profRepo = profRepo;
        }

        public async Task<IEnumerable<object>> BuscarAsync(string? termo, decimal? valorMax, string? categoria, bool? online, bool? presencial, bool? casal)
        {
            var lista = await _profRepo.BuscarComFiltrosAsync(termo, valorMax, categoria, online, presencial, casal);

            // Retorna projeção limpa sem expor SenhaHash do usuário
            return lista.Select(p => new
            {
                p.Id,
                Nome = p.Usuario?.Nome,
                Telefone = p.Usuario?.Telefone,
                p.Categoria,
                p.RegistroProfissional,
                p.TipoVinculo,
                p.NomeAgenciaOuClinica,
                p.Especialidade,
                p.ValorSessao,
                p.AtendimentoOnline,
                p.AtendimentoPresencial,
                p.TerapiaCasal,
                p.Endereco,
                p.Cidade,
                p.Latitude,
                p.Longitude,
                p.Bio
            });
        }

        public async Task<(bool Sucesso, string Mensagem)> SalvarPerfilAsync(int usuarioId, ProfissionalDTO dto)
        {
            var existente = await _profRepo.ObterPorUsuarioIdAsync(usuarioId);
            if (existente == null)
            {
                var novo = new PerfilProfissional
                {
                    UsuarioId = usuarioId,
                    Categoria = dto.Categoria,
                    RegistroProfissional = dto.RegistroProfissional,
                    TipoVinculo = dto.TipoVinculo,
                    NomeAgenciaOuClinica = dto.NomeAgenciaOuClinica,
                    Especialidade = dto.Especialidade,
                    ValorSessao = dto.ValorSessao,
                    AtendimentoOnline = dto.AtendimentoOnline,
                    AtendimentoPresencial = dto.AtendimentoPresencial,
                    TerapiaCasal = dto.TerapiaCasal,
                    Endereco = dto.Endereco,
                    Cidade = dto.Cidade,
                    Latitude = dto.Latitude,
                    Longitude = dto.Longitude,
                    Bio = dto.Bio
                };
                await _profRepo.AdicionarAsync(novo);
                return (true, "Perfil profissional criado.");
            }

            existente.Categoria = dto.Categoria;
            existente.RegistroProfissional = dto.RegistroProfissional;
            existente.TipoVinculo = dto.TipoVinculo;
            existente.NomeAgenciaOuClinica = dto.NomeAgenciaOuClinica;
            existente.Especialidade = dto.Especialidade;
            existente.ValorSessao = dto.ValorSessao;
            existente.AtendimentoOnline = dto.AtendimentoOnline;
            existente.AtendimentoPresencial = dto.AtendimentoPresencial;
            existente.TerapiaCasal = dto.TerapiaCasal;
            existente.Endereco = dto.Endereco;
            existente.Cidade = dto.Cidade;
            existente.Latitude = dto.Latitude;
            existente.Longitude = dto.Longitude;
            existente.Bio = dto.Bio;

            await _profRepo.AtualizarAsync(existente);
            return (true, "Perfil profissional atualizado.");
        }

        public async Task<bool> ExcluirPerfilAsync(int perfilId, int usuarioId, bool isAdmin)
        {
            var perfil = await _profRepo.ObterPorIdAsync(perfilId);
            if (perfil == null) return false;
            if (!isAdmin && perfil.UsuarioId != usuarioId) return false;

            await _profRepo.RemoverAsync(perfil);
            return true;
        }
    }
}
