namespace API_Banco_Geral.Model
{
    public class HistoricoAuditoria
    {
        public long Id { get; set; }
        public int UsuarioId { get; set; }
        public Usuario? Usuario { get; set; }

        public string Acao { get; set; } = string.Empty;
        public string? IpAcesso { get; set; }
        public DateTime DataEvento { get; set; } = DateTime.Now;
        public string? DescricaoDetalhada { get; set; }
    }
}
