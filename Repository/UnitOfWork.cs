using API_Banco_Geral.Data;
using API_Banco_Geral.Interface;

namespace API_Banco_Geral.Repository
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly AppDbContext _context;

        // Repositórios privados (Lazy Loading manual)
        private IContaRepository? _contas;
        private ITransferenciaRepository? _transferencias;
        private IUsuarioRepository? _usuarios;
        private IBancoRepository? _bancos;
        private IHistoricoRepository? _historicos;

        public UnitOfWork(AppDbContext context)
        {
            _context = context;
        }

        // Só instancia o repositório se ele for usado (Economiza memória)
        public IContaRepository Contas => _contas ??= new ContaRepository(_context);
        public ITransferenciaRepository Transferencias => _transferencias ??= new TransferenciaRepository(_context);
        public IUsuarioRepository Usuarios => _usuarios ??= new UsuarioRepository(_context);
        public IBancoRepository Bancos => _bancos ??= new BancoRepository(_context);
        public IHistoricoRepository Historicos => _historicos ??= new HistoricoRepository(_context);

        public async Task<bool> CommitAsync()
        {
            // Retorna true se houver mais de 0 alterações persistidas com sucesso
            return await _context.SaveChangesAsync() > 0;
        }

        public void Dispose()
        {
            _context.Dispose();
        }
    }
}