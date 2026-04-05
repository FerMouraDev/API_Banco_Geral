using API_Banco_Geral.Data;
using API_Banco_Geral.Interface;
using API_Banco_Geral.Model;
using Microsoft.EntityFrameworkCore;

namespace API_Banco_Geral.Repository
{
    public class ContaRepository : IContaRepository
    {
        private readonly AppDbContext _context;

        public ContaRepository(AppDbContext context)
        {
            _context = context;
        }

        // Implementação da Query exposta pela Interface
        public IQueryable<Conta> Query => _context.Set<Conta>();

        public async Task<Conta?> GetByIdAsync(int id)
            => await _context.Set<Conta>().FindAsync(id);


        public async Task<Conta?> GetFullIdentificationAsync(int bancoId, string agencia, string numero)
        {
            return await _context.Set<Conta>()
                .FirstOrDefaultAsync(c => c.BancoId == bancoId &&
                                          c.NumeroAgencia == agencia &&
                                          c.NumeroConta == numero);
        }

        public async Task<IEnumerable<Conta>> GetByUsuarioIdAsync(int usuarioId)
        {
            return await _context.Set<Conta>()
                .Where(c => c.UsuarioId == usuarioId)
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task AddAsync(Conta conta)
            => await _context.Set<Conta>().AddAsync(conta);

        public void Update(Conta conta)
            => _context.Set<Conta>().Update(conta);

        public void Delete(Conta conta)
            => _context.Set<Conta>().Remove(conta);

        public async Task<IEnumerable<Conta>> ObterTodasAsync()
        {
            // Utiliza o DbSet de Contas para retornar todos os registros de forma assíncrona
            return await _context.Conta
                                 .AsNoTracking() // Recomendado para listagens (melhora performance)
                                 .ToListAsync();
        }
    }
}