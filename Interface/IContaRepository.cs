using API_Banco_Geral.Model;

namespace API_Banco_Geral.Interface
{
    public interface IContaRepository
    {
        // Propriedade para filtros dinâmicos via LINQ no Controller
        IQueryable<Conta> Query { get; }

        Task<Conta?> GetByIdAsync(int id);
        Task<IEnumerable<Conta>> ObterTodasAsync();

        // Busca a conta específica usando a "Regra de Ouro" (Banco + Agência + Conta)
        Task<Conta?> GetFullIdentificationAsync(int bancoId, string agencia, string numero);

        Task<IEnumerable<Conta>> GetByUsuarioIdAsync(int usuarioId);

        void Update(Conta conta);

        Task AddAsync(Conta conta);

        // Opcional: Adicionado para manter o padrão de Repositório Pleno
        void Delete(Conta conta);
    }
}