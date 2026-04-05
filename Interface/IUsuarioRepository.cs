using API_Banco_Geral.Model;

namespace API_Banco_Geral.Interface
{
    public interface IUsuarioRepository
    {
        Task<IEnumerable<Usuario>> GetByNomeAsync(string nome);
        Task<IEnumerable<Usuario>> GetAllAsync();
        Task<Usuario?> GetByIdAsync(int id);
        Task<Usuario?> GetByCPFAsync(string cpf);
        Task AddAsync(Usuario usuario);
        void Update(Usuario usuario);
        IQueryable<Usuario> Query { get; }
        void Delete(Usuario usuario);
    }
}
