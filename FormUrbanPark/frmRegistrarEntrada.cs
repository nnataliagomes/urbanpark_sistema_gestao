using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using BackUrbanPark.Model.DTO;
using BackUrbanPark.Repository;

namespace FormUrbanPark
{
    public partial class frmRegistrarEntrada : Form
    {

        private string numVaga;
        private int idVaga;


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
        }

        private void btnBuscarPorPlaca_Click(object sender, EventArgs e)
        {
            DadosEntradaVeiculo? dadosVeiculo = new DadosEntradaVeiculo();

            dadosVeiculo = EntradaRepository.BuscarDadosPorPlaca(mskPlacaVeiculo.Text);

            if (dadosVeiculo == null)
            {
                MessageBox.Show("Veículo não encontrado", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }
            else
            {
                txtNomeCliente.Text = dadosVeiculo.NomeCliente;
                txtCorModelo.Text = $"{dadosVeiculo.Cor} {dadosVeiculo.Modelo}";
            }
        }
    }
}
