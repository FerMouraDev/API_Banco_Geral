using API_Banco_Geral.Model;

namespace API_Banco_Geral.Interface
{
    public interface IUnitOfWork : IDisposable
    {
        IContaRepository Contas { get; }
        ITransferenciaRepository Transferencias { get; }
        IUsuarioRepository Usuarios { get; }
        IBancoRepository Bancos { get; }
        IHistoricoRepository Historicos { get; }
        Task<bool> CommitAsync();
    }
}
