using API_Banco_Geral.Data;
using API_Banco_Geral.Interface;
using API_Banco_Geral.Model;
using Microsoft.EntityFrameworkCore;

namespace API_Banco_Geral.Repository
{
    public class HistoricoRepository : IHistoricoRepository
    {
        private readonly AppDbContext _context;
        public HistoricoRepository(AppDbContext context) => _context = context;

        public async Task AddAsync(HistoricoAuditoria historico) =>
            await _context.HistoricoAuditoria.AddAsync(historico);

        public async Task<IEnumerable<HistoricoAuditoria>> GetByUsuarioIdAsync(int usuarioId) =>
            await _context.HistoricoAuditoria
                .Where(h => h.UsuarioId == usuarioId)
                .OrderByDescending(h => h.DataEvento)
                .ToListAsync();
        public async Task<IEnumerable<HistoricoAuditoria>> GetAllAsync()
        {
            return await _context.HistoricoAuditoria
                .Include(h => h.Usuario) // Carrega os dados do usuário vinculado
                .OrderByDescending(h => h.DataEvento) // Mostra os eventos mais recentes primeiro
                .AsNoTracking() // Melhora a performance em consultas de leitura
                .ToListAsync();
        }
    }
}
