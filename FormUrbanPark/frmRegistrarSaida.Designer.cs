namespace FormUrbanPark
{
    partial class frmRegistrarSaida
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmRegistrarSaida));
            pnlCabecalho = new Panel();
            lblcabecalho = new Label();
            picLogoCabecalho = new PictureBox();
            lblSubtitulo2 = new Label();
            label3 = new Label();
            lblTitulo2 = new Label();
            mskPlacaVeiculo = new MaskedTextBox();
            lblPlacaVeiculo = new Label();
            grpDadosVeiculo = new GroupBox();
            lblVaga = new Label();
            txtNumeroVaga = new TextBox();
            lblCorModelo = new Label();
            txtCorModelo = new TextBox();
            txtNomeCliente = new TextBox();
            lblCliente = new Label();
            grpMovimentacao = new GroupBox();
            btnAtualizarDtHora = new Button();
            dtInfoHrSaida = new DateTimePicker();
            lblHoraSaida = new Label();
            dtInfoDtSaida = new DateTimePicker();
            lblDataSaida = new Label();
            lblDataHoraEntrada = new Label();
            dtInfoDtHoraEntrada = new MaskedTextBox();
            grpCalculo = new GroupBox();
            txtTarifaVigente = new MaskedTextBox();
            lblTarifaVigente = new Label();
            lblTempoPermanencia = new Label();
            txtInfoTempoPermanencia = new MaskedTextBox();
            lblValorAPagar = new Label();
            btnRegistrarSaida = new Button();
            btnCancelar = new Button();
            txtValorAPagar = new MaskedTextBox();
            pnlValorAPagar = new Panel();
            pnlCabecalho.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picLogoCabecalho).BeginInit();
            grpDadosVeiculo.SuspendLayout();
            grpMovimentacao.SuspendLayout();
            grpCalculo.SuspendLayout();
            pnlValorAPagar.SuspendLayout();
            SuspendLayout();
            // 
            // pnlCabecalho
            // 
            pnlCabecalho.BackColor = SystemColors.Highlight;
            pnlCabecalho.Controls.Add(lblcabecalho);
            pnlCabecalho.Controls.Add(picLogoCabecalho);
            pnlCabecalho.Controls.Add(lblSubtitulo2);
            pnlCabecalho.Controls.Add(label3);
            pnlCabecalho.Controls.Add(lblTitulo2);
            pnlCabecalho.Location = new Point(2, 1);
            pnlCabecalho.Name = "pnlCabecalho";
            pnlCabecalho.Size = new Size(835, 70);
            pnlCabecalho.TabIndex = 1;
            // 
            // lblcabecalho
            // 
            lblcabecalho.AutoSize = true;
            lblcabecalho.Font = new Font("Tahoma", 26.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblcabecalho.ForeColor = SystemColors.ButtonHighlight;
            lblcabecalho.Location = new Point(104, 13);
            lblcabecalho.Name = "lblcabecalho";
            lblcabecalho.Size = new Size(178, 42);
            lblcabecalho.TabIndex = 5;
            lblcabecalho.Text = "UrbanPark";
            // 
            // picLogoCabecalho
            // 
            picLogoCabecalho.Image = (Image)resources.GetObject("picLogoCabecalho.Image");
            picLogoCabecalho.Location = new Point(0, 0);
            picLogoCabecalho.Name = "picLogoCabecalho";
            picLogoCabecalho.Size = new Size(87, 70);
            picLogoCabecalho.SizeMode = PictureBoxSizeMode.StretchImage;
            picLogoCabecalho.TabIndex = 4;
            picLogoCabecalho.TabStop = false;
            // 
            // lblSubtitulo2
            // 
            lblSubtitulo2.AutoSize = true;
            lblSubtitulo2.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblSubtitulo2.ForeColor = SystemColors.ButtonHighlight;
            lblSubtitulo2.Location = new Point(325, 45);
            lblSubtitulo2.Name = "lblSubtitulo2";
            lblSubtitulo2.Size = new Size(234, 17);
            lblSubtitulo2.TabIndex = 2;
            lblSubtitulo2.Text = "Finalizar a movimentação do veículo";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI Semibold", 36F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ForeColor = SystemColors.ButtonHighlight;
            label3.Location = new Point(284, -3);
            label3.Name = "label3";
            label3.Size = new Size(41, 65);
            label3.TabIndex = 2;
            label3.Text = "|";
            // 
            // lblTitulo2
            // 
            lblTitulo2.AutoSize = true;
            lblTitulo2.Font = new Font("Segoe UI", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitulo2.ForeColor = Color.White;
            lblTitulo2.Location = new Point(320, 0);
            lblTitulo2.Name = "lblTitulo2";
            lblTitulo2.Size = new Size(211, 37);
            lblTitulo2.TabIndex = 1;
            lblTitulo2.Text = "Registrar Saída";
            // 
            // mskPlacaVeiculo
            // 
            mskPlacaVeiculo.Location = new Point(123, 48);
            mskPlacaVeiculo.Name = "mskPlacaVeiculo";
            mskPlacaVeiculo.Size = new Size(199, 33);
            mskPlacaVeiculo.TabIndex = 6;
            // 
            // lblPlacaVeiculo
            // 
            lblPlacaVeiculo.AutoSize = true;
            lblPlacaVeiculo.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblPlacaVeiculo.ForeColor = SystemColors.ControlText;
            lblPlacaVeiculo.Location = new Point(6, 55);
            lblPlacaVeiculo.Name = "lblPlacaVeiculo";
            lblPlacaVeiculo.Size = new Size(105, 17);
            lblPlacaVeiculo.TabIndex = 5;
            lblPlacaVeiculo.Text = "Placa do Veículo";
            // 
            // grpDadosVeiculo
            // 
            grpDadosVeiculo.Controls.Add(lblVaga);
            grpDadosVeiculo.Controls.Add(mskPlacaVeiculo);
            grpDadosVeiculo.Controls.Add(txtNumeroVaga);
            grpDadosVeiculo.Controls.Add(lblPlacaVeiculo);
            grpDadosVeiculo.Controls.Add(lblCorModelo);
            grpDadosVeiculo.Controls.Add(txtCorModelo);
            grpDadosVeiculo.Controls.Add(txtNomeCliente);
            grpDadosVeiculo.Controls.Add(lblCliente);
            grpDadosVeiculo.Font = new Font("Segoe UI Semibold", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            grpDadosVeiculo.ForeColor = SystemColors.Highlight;
            grpDadosVeiculo.Location = new Point(2, 77);
            grpDadosVeiculo.Name = "grpDadosVeiculo";
            grpDadosVeiculo.Size = new Size(328, 322);
            grpDadosVeiculo.TabIndex = 6;
            grpDadosVeiculo.TabStop = false;
            grpDadosVeiculo.Text = "Dados do Veículo";
            // 
            // lblVaga
            // 
            lblVaga.AutoSize = true;
            lblVaga.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblVaga.ForeColor = SystemColors.ControlText;
            lblVaga.Location = new Point(60, 221);
            lblVaga.Name = "lblVaga";
            lblVaga.Size = new Size(37, 17);
            lblVaga.TabIndex = 12;
            lblVaga.Text = "Vaga";
            // 
            // txtNumeroVaga
            // 
            txtNumeroVaga.Location = new Point(123, 212);
            txtNumeroVaga.Name = "txtNumeroVaga";
            txtNumeroVaga.Size = new Size(199, 33);
            txtNumeroVaga.TabIndex = 11;
            // 
            // lblCorModelo
            // 
            lblCorModelo.AutoSize = true;
            lblCorModelo.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblCorModelo.ForeColor = SystemColors.ControlText;
            lblCorModelo.Location = new Point(17, 169);
            lblCorModelo.Name = "lblCorModelo";
            lblCorModelo.Size = new Size(80, 17);
            lblCorModelo.TabIndex = 10;
            lblCorModelo.Text = "Cor/Modelo";
            // 
            // txtCorModelo
            // 
            txtCorModelo.Location = new Point(123, 160);
            txtCorModelo.Name = "txtCorModelo";
            txtCorModelo.Size = new Size(199, 33);
            txtCorModelo.TabIndex = 9;
            // 
            // txtNomeCliente
            // 
            txtNomeCliente.Location = new Point(123, 106);
            txtNomeCliente.Name = "txtNomeCliente";
            txtNomeCliente.Size = new Size(199, 33);
            txtNomeCliente.TabIndex = 8;
            // 
            // lblCliente
            // 
            lblCliente.AutoSize = true;
            lblCliente.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblCliente.ForeColor = SystemColors.ControlText;
            lblCliente.Location = new Point(50, 115);
            lblCliente.Name = "lblCliente";
            lblCliente.Size = new Size(49, 17);
            lblCliente.TabIndex = 5;
            lblCliente.Text = "Cliente";
            // 
            // grpMovimentacao
            // 
            grpMovimentacao.Controls.Add(btnAtualizarDtHora);
            grpMovimentacao.Controls.Add(dtInfoHrSaida);
            grpMovimentacao.Controls.Add(lblHoraSaida);
            grpMovimentacao.Controls.Add(dtInfoDtSaida);
            grpMovimentacao.Controls.Add(lblDataSaida);
            grpMovimentacao.Controls.Add(lblDataHoraEntrada);
            grpMovimentacao.Controls.Add(dtInfoDtHoraEntrada);
            grpMovimentacao.Font = new Font("Segoe UI Semibold", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            grpMovimentacao.ForeColor = SystemColors.Highlight;
            grpMovimentacao.Location = new Point(336, 77);
            grpMovimentacao.Name = "grpMovimentacao";
            grpMovimentacao.Size = new Size(490, 186);
            grpMovimentacao.TabIndex = 7;
            grpMovimentacao.TabStop = false;
            grpMovimentacao.Text = "Movimentação";
            // 
            // btnAtualizarDtHora
            // 
            btnAtualizarDtHora.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAtualizarDtHora.ForeColor = SystemColors.ControlText;
            btnAtualizarDtHora.ImageAlign = ContentAlignment.MiddleLeft;
            btnAtualizarDtHora.Location = new Point(372, 139);
            btnAtualizarDtHora.Name = "btnAtualizarDtHora";
            btnAtualizarDtHora.Size = new Size(83, 33);
            btnAtualizarDtHora.TabIndex = 13;
            btnAtualizarDtHora.Text = "Atualizar";
            btnAtualizarDtHora.UseVisualStyleBackColor = true;
            // 
            // dtInfoHrSaida
            // 
            dtInfoHrSaida.CalendarFont = new Font("Segoe UI", 8.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dtInfoHrSaida.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dtInfoHrSaida.Format = DateTimePickerFormat.Short;
            dtInfoHrSaida.Location = new Point(109, 139);
            dtInfoHrSaida.Name = "dtInfoHrSaida";
            dtInfoHrSaida.Size = new Size(125, 25);
            dtInfoHrSaida.TabIndex = 12;
            dtInfoHrSaida.Value = new DateTime(2026, 11, 30, 8, 28, 4, 0);
            // 
            // lblHoraSaida
            // 
            lblHoraSaida.AutoSize = true;
            lblHoraSaida.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblHoraSaida.ForeColor = SystemColors.ControlText;
            lblHoraSaida.Location = new Point(5, 147);
            lblHoraSaida.Name = "lblHoraSaida";
            lblHoraSaida.Size = new Size(92, 17);
            lblHoraSaida.TabIndex = 11;
            lblHoraSaida.Text = "Hora de saída";
            // 
            // dtInfoDtSaida
            // 
            dtInfoDtSaida.CalendarFont = new Font("Segoe UI", 8.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dtInfoDtSaida.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dtInfoDtSaida.Format = DateTimePickerFormat.Short;
            dtInfoDtSaida.Location = new Point(104, 99);
            dtInfoDtSaida.Name = "dtInfoDtSaida";
            dtInfoDtSaida.Size = new Size(130, 25);
            dtInfoDtSaida.TabIndex = 9;
            dtInfoDtSaida.Value = new DateTime(2026, 11, 30, 0, 0, 0, 0);
            dtInfoDtSaida.ValueChanged += dtInfoDtSaida_ValueChanged;
            // 
            // lblDataSaida
            // 
            lblDataSaida.AutoSize = true;
            lblDataSaida.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblDataSaida.ForeColor = SystemColors.ControlText;
            lblDataSaida.Location = new Point(8, 105);
            lblDataSaida.Name = "lblDataSaida";
            lblDataSaida.Size = new Size(90, 17);
            lblDataSaida.TabIndex = 8;
            lblDataSaida.Text = "Data de saída";
            // 
            // lblDataHoraEntrada
            // 
            lblDataHoraEntrada.AutoSize = true;
            lblDataHoraEntrada.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblDataHoraEntrada.ForeColor = SystemColors.ControlText;
            lblDataHoraEntrada.Location = new Point(8, 47);
            lblDataHoraEntrada.Name = "lblDataHoraEntrada";
            lblDataHoraEntrada.Size = new Size(141, 17);
            lblDataHoraEntrada.TabIndex = 7;
            lblDataHoraEntrada.Text = "Data/Hora de Entrada";
            // 
            // dtInfoDtHoraEntrada
            // 
            dtInfoDtHoraEntrada.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dtInfoDtHoraEntrada.Location = new Point(164, 44);
            dtInfoDtHoraEntrada.Name = "dtInfoDtHoraEntrada";
            dtInfoDtHoraEntrada.Size = new Size(213, 25);
            dtInfoDtHoraEntrada.TabIndex = 6;
            // 
            // grpCalculo
            // 
            grpCalculo.Controls.Add(txtTarifaVigente);
            grpCalculo.Controls.Add(lblTarifaVigente);
            grpCalculo.Controls.Add(lblTempoPermanencia);
            grpCalculo.Controls.Add(txtInfoTempoPermanencia);
            grpCalculo.Font = new Font("Segoe UI Semibold", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            grpCalculo.ForeColor = SystemColors.Highlight;
            grpCalculo.Location = new Point(336, 265);
            grpCalculo.Name = "grpCalculo";
            grpCalculo.Size = new Size(490, 101);
            grpCalculo.TabIndex = 11;
            grpCalculo.TabStop = false;
            grpCalculo.Text = "Cálculo do Estacionamento";
            // 
            // txtTarifaVigente
            // 
            txtTarifaVigente.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtTarifaVigente.Location = new Point(190, 58);
            txtTarifaVigente.Name = "txtTarifaVigente";
            txtTarifaVigente.Size = new Size(205, 25);
            txtTarifaVigente.TabIndex = 12;
            // 
            // lblTarifaVigente
            // 
            lblTarifaVigente.AutoSize = true;
            lblTarifaVigente.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTarifaVigente.ForeColor = SystemColors.ControlText;
            lblTarifaVigente.Location = new Point(77, 61);
            lblTarifaVigente.Name = "lblTarifaVigente";
            lblTarifaVigente.Size = new Size(90, 17);
            lblTarifaVigente.TabIndex = 8;
            lblTarifaVigente.Text = "Tarifa Vigente";
            // 
            // lblTempoPermanencia
            // 
            lblTempoPermanencia.AutoSize = true;
            lblTempoPermanencia.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTempoPermanencia.ForeColor = SystemColors.ControlText;
            lblTempoPermanencia.Location = new Point(17, 29);
            lblTempoPermanencia.Name = "lblTempoPermanencia";
            lblTempoPermanencia.Size = new Size(150, 17);
            lblTempoPermanencia.TabIndex = 7;
            lblTempoPermanencia.Text = "Tempo de Permanência";
            // 
            // txtInfoTempoPermanencia
            // 
            txtInfoTempoPermanencia.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtInfoTempoPermanencia.Location = new Point(190, 25);
            txtInfoTempoPermanencia.Name = "txtInfoTempoPermanencia";
            txtInfoTempoPermanencia.Size = new Size(205, 25);
            txtInfoTempoPermanencia.TabIndex = 6;
            // 
            // lblValorAPagar
            // 
            lblValorAPagar.AutoSize = true;
            lblValorAPagar.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblValorAPagar.ForeColor = Color.FromArgb(20, 30, 20);
            lblValorAPagar.Location = new Point(18, 11);
            lblValorAPagar.Name = "lblValorAPagar";
            lblValorAPagar.Size = new Size(148, 30);
            lblValorAPagar.TabIndex = 11;
            lblValorAPagar.Text = "Valor a Pagar:";
            // 
            // btnRegistrarSaida
            // 
            btnRegistrarSaida.BackColor = Color.ForestGreen;
            btnRegistrarSaida.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnRegistrarSaida.ForeColor = SystemColors.ButtonHighlight;
            btnRegistrarSaida.Image = (Image)resources.GetObject("btnRegistrarSaida.Image");
            btnRegistrarSaida.ImageAlign = ContentAlignment.MiddleLeft;
            btnRegistrarSaida.Location = new Point(524, 497);
            btnRegistrarSaida.Name = "btnRegistrarSaida";
            btnRegistrarSaida.Size = new Size(154, 40);
            btnRegistrarSaida.TabIndex = 12;
            btnRegistrarSaida.Text = "Registrar Saída";
            btnRegistrarSaida.TextAlign = ContentAlignment.MiddleRight;
            btnRegistrarSaida.UseVisualStyleBackColor = false;
            btnRegistrarSaida.Click += btnRegistrarSaida_Click;
            // 
            // btnCancelar
            // 
            btnCancelar.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnCancelar.Image = (Image)resources.GetObject("btnCancelar.Image");
            btnCancelar.ImageAlign = ContentAlignment.MiddleLeft;
            btnCancelar.Location = new Point(708, 497);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(107, 40);
            btnCancelar.TabIndex = 13;
            btnCancelar.Text = "Cancelar";
            btnCancelar.TextAlign = ContentAlignment.MiddleRight;
            btnCancelar.UseVisualStyleBackColor = true;
            // 
            // txtValorAPagar
            // 
            txtValorAPagar.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtValorAPagar.Location = new Point(189, 12);
            txtValorAPagar.Name = "txtValorAPagar";
            txtValorAPagar.Size = new Size(205, 33);
            txtValorAPagar.TabIndex = 13;
            // 
            // pnlValorAPagar
            // 
            pnlValorAPagar.BackColor = Color.FromArgb(215, 240, 215);
            pnlValorAPagar.BorderStyle = BorderStyle.FixedSingle;
            pnlValorAPagar.Controls.Add(lblValorAPagar);
            pnlValorAPagar.Controls.Add(txtValorAPagar);
            pnlValorAPagar.Location = new Point(336, 376);
            pnlValorAPagar.Name = "pnlValorAPagar";
            pnlValorAPagar.Size = new Size(490, 55);
            pnlValorAPagar.TabIndex = 14;
            // 
            // frmRegistrarSaida
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(838, 549);
            Controls.Add(pnlValorAPagar);
            Controls.Add(btnCancelar);
            Controls.Add(btnRegistrarSaida);
            Controls.Add(grpCalculo);
            Controls.Add(grpMovimentacao);
            Controls.Add(grpDadosVeiculo);
            Controls.Add(pnlCabecalho);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "frmRegistrarSaida";
            Text = "frmRegistrarSaida";
            Load += frmRegistrarSaida_Load;
            pnlCabecalho.ResumeLayout(false);
            pnlCabecalho.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picLogoCabecalho).EndInit();
            grpDadosVeiculo.ResumeLayout(false);
            grpDadosVeiculo.PerformLayout();
            grpMovimentacao.ResumeLayout(false);
            grpMovimentacao.PerformLayout();
            grpCalculo.ResumeLayout(false);
            grpCalculo.PerformLayout();
            pnlValorAPagar.ResumeLayout(false);
            pnlValorAPagar.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlCabecalho;
        private Label lblSubtitulo2;
        private Label label3;
        private Label lblTitulo2;
        private MaskedTextBox mskPlacaVeiculo;
        private Label lblPlacaVeiculo;
        private GroupBox grpDadosVeiculo;
        private Label lblCorModelo;
        private TextBox txtCorModelo;
        private TextBox txtNomeCliente;
        private Label lblCliente;
        private Label lblVaga;
        private TextBox txtNumeroVaga;
        private GroupBox grpMovimentacao;
        private DateTimePicker dtInfoDtSaida;
        private Label lblDataSaida;
        private Label lblDataHoraEntrada;
        private MaskedTextBox dtInfoDtHoraEntrada;
        private Label lblHoraSaida;
        private GroupBox grpCalculo;
        private Label lblValorAPagar;
        private Label lblTarifaVigente;
        private Label lblTempoPermanencia;
        private MaskedTextBox txtInfoTempoPermanencia;
        private MaskedTextBox txtTarifaVigente;
        private Button btnRegistrarSaida;
        private Button btnCancelar;
        private DateTimePicker dtInfoHrSaida;
        private MaskedTextBox txtValorAPagar;
        private PictureBox picLogoCabecalho;
        private Panel pnlValorAPagar;
        private Label lblcabecalho;
        private Button btnAtualizarDtHora;
    }
}