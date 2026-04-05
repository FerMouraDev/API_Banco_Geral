namespace API_Banco_Geral.Enum
{
    public class Enum
    {
        public enum TipoConta { Corrente = 1, Poupanca = 2 }

        public enum TipoOperacao { Saque = 1, Deposito = 2, Transferencia = 3, PIX = 4 }

        public enum StatusTransferencia { Concluida = 1, Pendente = 2, Estornada = 3 }
    }
}
