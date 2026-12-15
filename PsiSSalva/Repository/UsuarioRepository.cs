using Microsoft.EntityFrameworkCore;
using PsiSSalva.Data;
using PsiSSalva.Interfaces;
using PsiSSalva.Models;

namespace PsiSSalva.Repository
{
    public class UsuarioRepository : IUsuarioRepository
    {
        private readonly AppDbContext _context;
        public UsuarioRepository(AppDbContext context) => _context = context;

        public async Task<Usuario?> ObterPorEmailAsync(string email) =>
            await _context.Usuarios.Include(u => u.PerfilProfissional).FirstOrDefaultAsync(u => u.Email == email);

        public async Task<Usuario?> ObterPorIdAsync(int id) =>
            await _context.Usuarios.Include(u => u.PerfilProfissional).FirstOrDefaultAsync(u => u.Id == id);

        public async Task<IEnumerable<Usuario>> ListarTodosAsync() =>
            await _context.Usuarios.Include(u => u.PerfilProfissional).ToListAsync();

        public async Task AdicionarAsync(Usuario usuario)
        {
            _context.Usuarios.Add(usuario);
            await _context.SaveChangesAsync();
        }

        public async Task AtualizarAsync(Usuario usuario)
        {
            _context.Usuarios.Update(usuario);
            await _context.SaveChangesAsync();
        }

        public async Task RemoverAsync(Usuario usuario)
        {
            _context.Usuarios.Remove(usuario);
            await _context.SaveChangesAsync();
        }
    }
}
