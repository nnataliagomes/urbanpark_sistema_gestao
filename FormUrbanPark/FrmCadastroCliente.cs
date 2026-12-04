using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using BackUrbanPark.Model;
using backUrbanPark.Repository;

namespace FormUrbanPark
{
    public partial class FrmCadastroCliente : Form
    {
        private string _nomeCliente;
        private string _telefoneCliente;
        private string _cpfCliente;
        private string _emailCliente;
        private DateTime _dataCadastroCliente;

        private dadosCadastroCliente? dadosCliente = null;


        public FrmCadastroCliente()
        {
            InitializeComponent();
        }


        private void btnRegistrarCliente_Click(object sender, EventArgs e)
        {
            //criar um objeto de movimentação seguindo as info da tabela de movimentação no banco de dados

            if (dadosCliente == null)
            {
                MessageBox.Show("Não foi possível encontrar o veículo");
                return;
            }

            DateTime dataHoraEntrada = dtInfoDtEntrada.Value.Date
                .AddHours(dtInfoHrEntrada.Value.Hour)
                .AddMinutes(dtInfoHrEntrada.Value.Minute)
                .AddSeconds(dtInfoHrEntrada.Value.Second);

            MessageBox.Show(dataHoraEntrada.ToString());

            int idVeiculo = dadosVeiculo.IdVeiculo;
            int idVaga = this.idVaga;
            int idFuncionario = 3;

            Movimentacao novaMovimentacao = new Movimentacao
                (
                    idVeiculo,
                    idVaga,
                    idFuncionario,
                    dataHoraEntrada
                );
            if (MovimentacaoRepository.RegistrarEntrada(novaMovimentacao))
            {
                MessageBox.Show("Movimentação registrada com sucesso.", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
    }
}
