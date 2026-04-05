using API_Banco_Geral.Data;
using API_Banco_Geral.Interface;
using API_Banco_Geral.Model;
using Microsoft.EntityFrameworkCore;

namespace API_Banco_Geral.Repository
{
    public class BancoRepository : IBancoRepository
    {
        private readonly AppDbContext _context;

        public BancoRepository(AppDbContext context)
        {
            _context = context;
        }

        // --- MÉTODOS DE LEITURA (READ) ---

        public async Task<Banco?> GetByIdAsync(int id)
            => await _context.Banco.FindAsync(id);

        public async Task<Banco?> GetByNumeroAsync(string numero)
            => await _context.Banco.FirstOrDefaultAsync(b => b.Numero == numero);

        public async Task<IEnumerable<Banco>> GetAllAsync()
            => await _context.Banco.ToListAsync();


        // --- MÉTODOS DE ESCRITA (WRITE) ---

        public async Task AddAsync(Banco banco)
        {
            await _context.Banco.AddAsync(banco);
        }

        public void Update(Banco banco)
        {
            // No EF Core, Attach ou Update marcam a entidade como Modified
            _context.Banco.Update(banco);
        }

        public void Delete(Banco banco)
        {
            _context.Banco.Remove(banco);
        }
    }
}
