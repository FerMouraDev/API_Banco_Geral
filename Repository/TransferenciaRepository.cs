using API_Banco_Geral.Data;
using API_Banco_Geral.Interface;
using API_Banco_Geral.Model;
using Microsoft.EntityFrameworkCore;

namespace API_Banco_Geral.Repository
{
    public class TransferenciaRepository : ITransferenciaRepository
    {
        private readonly AppDbContext _context;

        // Implementação da Query: expõe o DbSet como IQueryable
        public IQueryable<Transferencia> Query => _context.Transferencia.AsQueryable();

        public TransferenciaRepository(AppDbContext context) => _context = context;

        public async Task<Transferencia?> GetByIdAsync(Guid id) =>
            await _context.Transferencia
                .Include(t => t.ContaOrigem)
                .Include(t => t.ContaDestino)
                .FirstOrDefaultAsync(t => t.Id == id);

        public async Task AddAsync(Transferencia transferencia) =>
            await _context.Transferencia.AddAsync(transferencia);

        public async Task<IEnumerable<Transferencia>> GetExtratoAsync(int contaId) =>
            await _context.Transferencia
                .Where(t => t.ContaOrigemId == contaId || t.ContaDestinoId == contaId)
                .OrderByDescending(t => t.DataOperacao)
                .ToListAsync();

        public async Task<IEnumerable<Transferencia>> GetAllAsync()
        {
            // Retorna todas as transferências ordenadas pela data mais recente
            return await _context.Transferencia
                .Include(t => t.ContaOrigem)  // Inclui os dados da conta de origem
                .Include(t => t.ContaDestino) // Inclui os dados da conta de destino
                .AsNoTracking()               // Melhora a performance em consultas de leitura
                .OrderByDescending(t => t.DataOperacao)
                .ToListAsync();
        }

        public async Task<IEnumerable<Transferencia>> GetFiltradoAsync(int? origemId, int? destinoId)
        {
            // Inicia a query a partir do DbSet de Transferencia
            var query = _context.Transferencia.AsQueryable();

            // Aplica o filtro de Conta Origem se um ID válido for enviado
            if (origemId.HasValue && origemId > 0)
            {
                query = query.Where(t => t.ContaOrigemId == origemId);
            }

            // Aplica o filtro de Conta Destino se um ID válido for enviado
            if (destinoId.HasValue && destinoId > 0)
            {
                query = query.Where(t => t.ContaDestinoId == destinoId);
            }

            // Executa a busca incluindo as referências e ordenando por data
            return await query
                .Include(t => t.ContaOrigem)  // Garante que a conta apareça na grade
                .Include(t => t.ContaDestino) // Garante que a conta apareça na grade
                .AsNoTracking()
                .OrderByDescending(t => t.DataOperacao)
                .ToListAsync();
        }
    }
}