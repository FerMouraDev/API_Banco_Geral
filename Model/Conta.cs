using static API_Banco_Geral.Enum.Enum;

namespace API_Banco_Geral.Model
{
    public class Conta
    {
        public int Id { get; set; }

        public int BancoId { get; set; }
        public Banco? Banco { get; set; } // Propriedade de Navegação

        public string NumeroAgencia { get; set; } = string.Empty;
        public string NumeroConta { get; set; } = string.Empty;
        public string DigitoVerificador { get; set; } = string.Empty;

        public TipoConta TipoConta { get; set; }
        public decimal Saldo { get; set; }

        public int UsuarioId { get; set; }
        public Usuario? Usuario { get; set; } // Propriedade de Navegação

        public bool Status { get; set; } = true;
    }
}
