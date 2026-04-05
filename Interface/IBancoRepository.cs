using API_Banco_Geral.Model;

namespace API_Banco_Geral.Interface
{
    public interface IBancoRepository
    {
        Task<Banco?> GetByIdAsync(int id);
        Task<Banco?> GetByNumeroAsync(string numero);
        Task<IEnumerable<Banco>> GetAllAsync();
        Task AddAsync(Banco banco); // Adicione esta
        void Update(Banco banco);   // Adicione esta
        void Delete(Banco banco);   // Adicione esta
    }
}
