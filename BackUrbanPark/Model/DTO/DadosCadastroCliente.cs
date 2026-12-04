using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BackUrbanPark.Model.DTO
{
    internal class DadosCadastroCliente
    {
        private string _nomeCliente;
        private string _telefoneCliente;
        private string _cpfCliente;
        private string _emailCliente;
        private DateTime _dataCadastroCliente;

        public global::System.String NomeCliente { get => _nomeCliente; set => _nomeCliente = value; }
        public global::System.String TelefoneCliente { get => _telefoneCliente; set => _telefoneCliente = value; }
        public global::System.String CpfCliente { get => _cpfCliente; set => _cpfCliente = value; }
        public global::System.String EmailCliente { get => _emailCliente; set => _emailCliente = value; }
        public DateTime DataCadastroCliente { get => _dataCadastroCliente; set => _dataCadastroCliente = value; }





    }
}
