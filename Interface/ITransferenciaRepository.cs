using API_Banco_Geral.Model;

namespace API_Banco_Geral.Interface
{
    public interface ITransferenciaRepository
    {
        Task<Transferencia?> GetByIdAsync(Guid id);

        Task AddAsync(Transferencia transferencia);

        Task<IEnumerable<Transferencia>> GetExtratoAsync(int contaId);

        // Método para listar tudo, usado quando o filtro é "--- Todas ---"
        Task<IEnumerable<Transferencia>> GetAllAsync();

        // NOVO: Método de filtro por Origem e Destino para resolver o erro no Controller
        Task<IEnumerable<Transferencia>> GetFiltradoAsync(int? origemId, int? destinoId);

        // Expõe a consulta para filtros dinâmicos via LINQ no Controller
        IQueryable<Transferencia> Query { get; }
    }
}
