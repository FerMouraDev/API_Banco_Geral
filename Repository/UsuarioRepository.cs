using API_Banco_Geral.Data;
using API_Banco_Geral.Interface;
using API_Banco_Geral.Model;
using Microsoft.EntityFrameworkCore;

namespace API_Banco_Geral.Repository
{
    public class UsuarioRepository : IUsuarioRepository
    {
        private readonly AppDbContext _context;
        public UsuarioRepository(AppDbContext context) => _context = context;

        public async Task<Usuario?> GetByIdAsync(int id) => await _context.Usuario.FindAsync(id);

        public async Task<Usuario?> GetByCPFAsync(string cpf) =>
            await _context.Usuario.FirstOrDefaultAsync(u => u.CPF == cpf);

        public async Task AddAsync(Usuario usuario) => await _context.Usuario.AddAsync(usuario);

        public void Update(Usuario usuario) => _context.Usuario.Update(usuario);
        public async Task<IEnumerable<Usuario>> GetByNomeAsync(string nome)
        {
            return await _context.Usuario
                .Where(u => u.Nome.Contains(nome))
                .ToListAsync();
        }

        public async Task<IEnumerable<Usuario>> GetAllAsync()
        {
            return await _context.Usuario
                .AsNoTracking()
                .ToListAsync();
        }

        public IQueryable<Usuario> Query => _context.Usuario;

        public void Delete(Usuario usuario) => _context.Usuario.Remove(usuario);
    }
}
