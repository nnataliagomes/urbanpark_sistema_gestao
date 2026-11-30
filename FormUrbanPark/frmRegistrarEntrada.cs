using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using backUrbanPark.Repository;
using BackUrbanPark.Model;
using BackUrbanPark.Model.DTO;
using BackUrbanPark.Repository;

namespace FormUrbanPark
{
    public partial class frmRegistrarEntrada : Form
    {

        private string numVaga;
        private int idVaga;

        private DadosEntradaVeiculo? dadosVeiculo = null; //não precisa de método get/set


        public frmRegistrarEntrada()
        {
            InitializeComponent();
        }

        public frmRegistrarEntrada(string numVaga, int idVaga) : this()
        {
            this.numVaga = numVaga;
            this.idVaga = idVaga;
        }

        private void frmRegistrarEntrada_Load(object sender, EventArgs e)
        {
            txtVagaSelecionada.Text = numVaga;
            txtVagaSelecionada.Enabled = false;
            dtInfoDtEntrada.Value = DateTime.Now;
            dtInfoHrEntrada.Value = DateTime.Today
                .AddHours(DateTime.Now.Hour)
                .AddMinutes(DateTime.Now.Minute);

            dtInfoDtEntrada.Enabled = false;
            dtInfoHrEntrada.Enabled = false;
        }

        private void btnBuscarPorPlaca_Click(object sender, EventArgs e)
        {
            dadosVeiculo = new DadosEntradaVeiculo(); //criar uma variável global a partir dessa variavel


            dadosVeiculo = EntradaRepository.BuscarDadosPorPlaca(mskPlacaVeiculo.Text);

            if (dadosVeiculo == null)
            {
                MessageBox.Show("Veículo não encontrado", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);

                btnRegistrarEntrada.Enabled = false;
                txtNomeCliente.Clear();
                txtCorModelo.Clear();
                return;
            }
            btnRegistrarEntrada.Enabled = true;
            txtNomeCliente.Text = dadosVeiculo.NomeCliente;
            txtCorModelo.Text = $"{dadosVeiculo.Cor} {dadosVeiculo.Modelo}";
        }

        private void btnRegistrarEntrada_Click(object sender, EventArgs e)
        {
            //criar um objeto de movimentação seguindo as info da tabela de movimentação no banco de dados

            if (dadosVeiculo == null)
            {
                MessageBox.Show("Não foi possível encontrar o veículo");
                return;
            }

            DateTime dataHoraEntrada = dtInfoDtEntrada.Value.Date
                .AddHours(dtInfoHrEntrada.Value.Hour)
                .AddMinutes(dtInfoHrEntrada.Value.Minute)
                .AddSeconds(dtInfoHrEntrada.Value.Second);

            MessageBox.Show(dataHoraEntrada.ToString());
            0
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
