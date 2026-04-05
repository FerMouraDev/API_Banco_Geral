using API_Banco_Geral.Model;

namespace API_Banco_Geral.Interface
{
    public interface IHistoricoRepository
    {
        Task AddAsync(HistoricoAuditoria historico);
        Task<IEnumerable<HistoricoAuditoria>> GetByUsuarioIdAsync(int usuarioId);

        // NOVO: Retorna todos os logs de auditoria para a grade inicial
        Task<IEnumerable<HistoricoAuditoria>> GetAllAsync();
    }
}
