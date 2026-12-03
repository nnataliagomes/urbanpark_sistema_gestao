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
using BackUrbanPark.Model.DTO;
using BackUrbanPark.Repository;
using BackUrbanPark.Services;

namespace FormUrbanPark
{
    public partial class frmRegistrarSaida : Form
    {
        private string _numVaga;
        private int _idVaga;

        private DadosSaidaVeiculo? dadosSaida = null;
        private decimal vlrPagamento = 0;
        DateTime dataHoraSaida;

        public frmRegistrarSaida()
        {
            InitializeComponent();
        }

        public frmRegistrarSaida(string numVaga, int idVaga) : this()
        {
            _numVaga = numVaga;
            _idVaga = idVaga;

        }


        private void frmRegistrarSaida_Load(object sender, EventArgs e)
        {
            dadosSaida = SaidaRepository.BuscarMovimentacaoAbertaPorIdVaga(_idVaga);

            if (dadosSaida == null)
            {
                MessageBox.Show("Movimentação não encontrada", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }

            mskPlacaVeiculo.Text = dadosSaida.Placa;
            txtNomeCliente.Text = dadosSaida.NomeCliente;
            txtCorModelo.Text = $"{dadosSaida.Cor}/{dadosSaida.Modelo}";
            txtNumeroVaga.Text = dadosSaida.NumeroVaga.ToString();
            dtInfoDtHoraEntrada.Text = dadosSaida.DataHoraEntrada.ToString();

            atualizarHorarioSaida();

            DateTime dataHoraSaida = dtInfoDtSaida.Value
                .AddHours(dtInfoHrSaida.Value.Hour)
                .AddMinutes(dtInfoHrSaida.Value.Minute)
                .AddSeconds(dtInfoHrSaida.Value.Second);

            //MessageBox.Show(dataHoraSaida.ToString());

            calcularDiferencaPermanencia(dadosSaida.DataHoraEntrada, dataHoraSaida);

        }

        private void btnAtualizarDtHora_Click(object sender, EventArgs e)
        {
            atualizarHorarioSaida();
        }


        private void atualizarHorarioSaida()
        {
            dtInfoDtSaida.Value = DateTime.Now.Date;
            dtInfoHrSaida.Value = DateTime.Today
                .AddHours(DateTime.Now.Hour)
                .AddMinutes(DateTime.Now.Minute);
        }

        private void calcularDiferencaPermanencia(DateTime hInicio, DateTime hFim)
        {
            TimeSpan diferenca = hFim - hInicio;

            int qtdTotalHoras = (int)diferenca.TotalHours;

            int qtdHoras = diferenca.Hours;
            int qtdMinutes = diferenca.Minutes;
            int qtdDias = diferenca.Days;


            decimal vlrPagamento = TarifaService.calcularPagamento(qtdDias, qtdHoras, qtdMinutes);



            if (qtdDias >= 1)
            {
                txtInfoTempoPermanencia.Text = $"{qtdDias.ToString()} {(qtdDias > 1 ? "dias" : "dia")}, {qtdHoras:D2}:{qtdMinutes:D2}";
            }
            else
            {
                txtInfoTempoPermanencia.Text = $"{qtdHoras:D2}:{qtdMinutes:C2}";
            }
            txtValorAPagar.Text = vlrPagamento.ToString("C2");

        }


        private void btnCancelar_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void btnRegistrarSaida_Click(object sender, EventArgs e)
        {
            if (dadosSaida == null)
            {
                MessageBox.Show("Movimentação não encontrada", "Atenção",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return;
            }

            bool sucesso = SaidaRepository.RegistrarSaida(dadosSaida.IdMovimentacao, dataHoraSaida, vlrPagamento);

            if (sucesso)
            {
                MessageBox.Show("Saída de veículo registrada com sucesso!", "sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }

            this.DialogResult = DialogResult.OK;
        }

        private void dtInfoDtSaida_ValueChanged(object sender, EventArgs e)
        {

        }
    }
}
