using static API_Banco_Geral.Enum.Enum;

namespace API_Banco_Geral.Model
{
    public class Transferencia
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        public int? ContaOrigemId { get; set; }
        public Conta? ContaOrigem { get; set; }

        public int? ContaDestinoId { get; set; }
        public Conta? ContaDestino { get; set; }

        public decimal Valor { get; set; }
        public DateTime DataOperacao { get; set; } = DateTime.Now;
        public TipoOperacao TipoOperacao { get; set; }
        public StatusTransferencia Status { get; set; } = StatusTransferencia.Concluida;
    }
}
