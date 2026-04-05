using API_Banco_Geral.Model;
using Microsoft.EntityFrameworkCore;

namespace API_Banco_Geral.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        // Aqui você mapeia suas tabelas
        public DbSet<Banco> Banco { get; set; }
        public DbSet<Usuario> Usuario { get; set; }
        public DbSet<Conta> Conta { get; set; }
        public DbSet<Transferencia> Transferencia { get; set; }
        public DbSet<HistoricoAuditoria> HistoricoAuditoria { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Configuração da "Regra de Ouro" (Unique Composto)
            modelBuilder.Entity<Conta>()
                .HasIndex(c => new { c.BancoId, c.NumeroAgencia, c.NumeroConta })
                .IsUnique();

            // Configuração de Precisão do Decimal
            modelBuilder.Entity<Conta>()
                .Property(c => c.Saldo)
                .HasPrecision(18, 4);

            base.OnModelCreating(modelBuilder);
        }
    }
}
