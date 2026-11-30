namespace FormUrbanPark
{
    partial class frmRegistrarEntrada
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmRegistrarEntrada));
            pnlCabecalho = new Panel();
            picLogoCabecalho = new PictureBox();
            lblSubtitulo = new Label();
            label4 = new Label();
            label3 = new Label();
            lblcabecalho = new Label();
            lblTitulo = new Label();
            grpBuscarVeiculo = new GroupBox();
            btnBuscarPorPlaca = new Button();
            mskPlacaVeiculo = new MaskedTextBox();
            label1 = new Label();
            grpDadosVeiculo = new GroupBox();
            label2 = new Label();
            txtCorModelo = new TextBox();
            txtNomeCliente = new TextBox();
            lblCliente = new Label();
            grpMovimentacao = new GroupBox();
            dtInfoHrEntrada = new DateTimePicker();
            dtInfoDtEntrada = new DateTimePicker();
            lblHoraEntrada = new Label();
            lblDataEntrada = new Label();
            txtVagaSelecionada = new MaskedTextBox();
            lblVagaSelecionada = new Label();
            btnRegistrarEntrada = new Button();
            btnCancelar = new Button();
            pnlCabecalho.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picLogoCabecalho).BeginInit();
            grpBuscarVeiculo.SuspendLayout();
            grpDadosVeiculo.SuspendLayout();
            grpMovimentacao.SuspendLayout();
            SuspendLayout();
            // 
            // pnlCabecalho
            // 
            pnlCabecalho.BackColor = SystemColors.Highlight;
            pnlCabecalho.Controls.Add(picLogoCabecalho);
            pnlCabecalho.Controls.Add(lblSubtitulo);
            pnlCabecalho.Controls.Add(label4);
            pnlCabecalho.Controls.Add(label3);
            pnlCabecalho.Controls.Add(lblcabecalho);
            pnlCabecalho.Controls.Add(lblTitulo);
            pnlCabecalho.Location = new Point(3, 2);
            pnlCabecalho.Name = "pnlCabecalho";
            pnlCabecalho.Size = new Size(795, 70);
            pnlCabecalho.TabIndex = 0;
            // 
            // picLogoCabecalho
            // 
            picLogoCabecalho.Image = (Image)resources.GetObject("picLogoCabecalho.Image");
            picLogoCabecalho.Location = new Point(0, 0);
            picLogoCabecalho.Name = "picLogoCabecalho";
            picLogoCabecalho.Size = new Size(100, 70);
            picLogoCabecalho.SizeMode = PictureBoxSizeMode.StretchImage;
            picLogoCabecalho.TabIndex = 15;
            picLogoCabecalho.TabStop = false;
            // 
            // lblSubtitulo
            // 
            lblSubtitulo.AutoSize = true;
            lblSubtitulo.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblSubtitulo.ForeColor = SystemColors.ButtonHighlight;
            lblSubtitulo.Location = new Point(323, 43);
            lblSubtitulo.Name = "lblSubtitulo";
            lblSubtitulo.Size = new Size(220, 17);
            lblSubtitulo.TabIndex = 2;
            lblSubtitulo.Text = "Iniciar a movimentação do veículo";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.ForeColor = SystemColors.ButtonHighlight;
            label4.Location = new Point(284, 29);
            label4.Name = "label4";
            label4.Size = new Size(26, 37);
            label4.TabIndex = 3;
            label4.Text = "|";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ForeColor = SystemColors.ButtonHighlight;
            label3.Location = new Point(284, -7);
            label3.Name = "label3";
            label3.Size = new Size(26, 37);
            label3.TabIndex = 2;
            label3.Text = "|";
            // 
            // lblcabecalho
            // 
            lblcabecalho.AutoSize = true;
            lblcabecalho.Font = new Font("Tahoma", 26.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblcabecalho.ForeColor = SystemColors.ButtonHighlight;
            lblcabecalho.Location = new Point(106, 12);
            lblcabecalho.Name = "lblcabecalho";
            lblcabecalho.Size = new Size(178, 42);
            lblcabecalho.TabIndex = 2;
            lblcabecalho.Text = "UrbanPark";
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.Font = new Font("Segoe UI", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitulo.ForeColor = SystemColors.ButtonHighlight;
            lblTitulo.Location = new Point(319, 0);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(240, 37);
            lblTitulo.TabIndex = 1;
            lblTitulo.Text = "Registrar Entrada";
            // 
            // grpBuscarVeiculo
            // 
            grpBuscarVeiculo.Controls.Add(btnBuscarPorPlaca);
            grpBuscarVeiculo.Controls.Add(mskPlacaVeiculo);
            grpBuscarVeiculo.Controls.Add(label1);
            grpBuscarVeiculo.Font = new Font("Segoe UI Semibold", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            grpBuscarVeiculo.ForeColor = SystemColors.Highlight;
            grpBuscarVeiculo.Location = new Point(3, 71);
            grpBuscarVeiculo.Name = "grpBuscarVeiculo";
            grpBuscarVeiculo.Size = new Size(795, 80);
            grpBuscarVeiculo.TabIndex = 4;
            grpBuscarVeiculo.TabStop = false;
            grpBuscarVeiculo.Text = "Buscar Veículo";
            // 
            // btnBuscarPorPlaca
            // 
            btnBuscarPorPlaca.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnBuscarPorPlaca.ForeColor = SystemColors.ControlText;
            btnBuscarPorPlaca.Image = (Image)resources.GetObject("btnBuscarPorPlaca.Image");
            btnBuscarPorPlaca.ImageAlign = ContentAlignment.MiddleLeft;
            btnBuscarPorPlaca.Location = new Point(384, 32);
            btnBuscarPorPlaca.Name = "btnBuscarPorPlaca";
            btnBuscarPorPlaca.Size = new Size(217, 33);
            btnBuscarPorPlaca.TabIndex = 7;
            btnBuscarPorPlaca.Text = "Buscar por Placa";
            btnBuscarPorPlaca.UseVisualStyleBackColor = true;
            btnBuscarPorPlaca.Click += btnBuscarPorPlaca_Click;
            // 
            // mskPlacaVeiculo
            // 
            mskPlacaVeiculo.Location = new Point(165, 32);
            mskPlacaVeiculo.Name = "mskPlacaVeiculo";
            mskPlacaVeiculo.Size = new Size(213, 33);
            mskPlacaVeiculo.TabIndex = 6;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = SystemColors.ControlText;
            label1.Location = new Point(18, 39);
            label1.Name = "label1";
            label1.Size = new Size(108, 17);
            label1.TabIndex = 5;
            label1.Text = "Placa do Veículo:";
            // 
            // grpDadosVeiculo
            // 
            grpDadosVeiculo.Controls.Add(label2);
            grpDadosVeiculo.Controls.Add(txtCorModelo);
            grpDadosVeiculo.Controls.Add(txtNomeCliente);
            grpDadosVeiculo.Controls.Add(lblCliente);
            grpDadosVeiculo.Font = new Font("Segoe UI Semibold", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            grpDadosVeiculo.ForeColor = SystemColors.Highlight;
            grpDadosVeiculo.Location = new Point(3, 157);
            grpDadosVeiculo.Name = "grpDadosVeiculo";
            grpDadosVeiculo.Size = new Size(378, 206);
            grpDadosVeiculo.TabIndex = 5;
            grpDadosVeiculo.TabStop = false;
            grpDadosVeiculo.Text = "Dados do Veículo";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = SystemColors.ControlText;
            label2.Location = new Point(18, 151);
            label2.Name = "label2";
            label2.Size = new Size(80, 17);
            label2.TabIndex = 10;
            label2.Text = "Cor/Modelo";
            // 
            // txtCorModelo
            // 
            txtCorModelo.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtCorModelo.Location = new Point(117, 142);
            txtCorModelo.Name = "txtCorModelo";
            txtCorModelo.Size = new Size(199, 29);
            txtCorModelo.TabIndex = 9;
            // 
            // txtNomeCliente
            // 
            txtNomeCliente.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtNomeCliente.Location = new Point(117, 64);
            txtNomeCliente.Name = "txtNomeCliente";
            txtNomeCliente.Size = new Size(199, 29);
            txtNomeCliente.TabIndex = 8;
            // 
            // lblCliente
            // 
            lblCliente.AutoSize = true;
            lblCliente.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblCliente.ForeColor = SystemColors.ControlText;
            lblCliente.Location = new Point(46, 73);
            lblCliente.Name = "lblCliente";
            lblCliente.Size = new Size(49, 17);
            lblCliente.TabIndex = 5;
            lblCliente.Text = "Cliente";
            // 
            // grpMovimentacao
            // 
            grpMovimentacao.Controls.Add(dtInfoHrEntrada);
            grpMovimentacao.Controls.Add(dtInfoDtEntrada);
            grpMovimentacao.Controls.Add(lblHoraEntrada);
            grpMovimentacao.Controls.Add(lblDataEntrada);
            grpMovimentacao.Controls.Add(txtVagaSelecionada);
            grpMovimentacao.Controls.Add(lblVagaSelecionada);
            grpMovimentacao.Font = new Font("Segoe UI Semibold", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            grpMovimentacao.ForeColor = SystemColors.Highlight;
            grpMovimentacao.Location = new Point(387, 157);
            grpMovimentacao.Name = "grpMovimentacao";
            grpMovimentacao.Size = new Size(411, 206);
            grpMovimentacao.TabIndex = 6;
            grpMovimentacao.TabStop = false;
            grpMovimentacao.Text = "Movimentação";
            // 
            // dtInfoHrEntrada
            // 
            dtInfoHrEntrada.CalendarFont = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dtInfoHrEntrada.CustomFormat = "HH:mm";
            dtInfoHrEntrada.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dtInfoHrEntrada.Format = DateTimePickerFormat.Custom;
            dtInfoHrEntrada.Location = new Point(172, 142);
            dtInfoHrEntrada.Name = "dtInfoHrEntrada";
            dtInfoHrEntrada.ShowUpDown = true;
            dtInfoHrEntrada.Size = new Size(213, 25);
            dtInfoHrEntrada.TabIndex = 10;
            dtInfoHrEntrada.Value = new DateTime(2026, 11, 30, 8, 28, 32, 0);
            // 
            // dtInfoDtEntrada
            // 
            dtInfoDtEntrada.CalendarFont = new Font("Segoe UI", 8.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dtInfoDtEntrada.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dtInfoDtEntrada.Format = DateTimePickerFormat.Short;
            dtInfoDtEntrada.Location = new Point(172, 98);
            dtInfoDtEntrada.Name = "dtInfoDtEntrada";
            dtInfoDtEntrada.Size = new Size(213, 25);
            dtInfoDtEntrada.TabIndex = 9;
            dtInfoDtEntrada.Value = new DateTime(2026, 11, 30, 0, 0, 0, 0);
            // 
            // lblHoraEntrada
            // 
            lblHoraEntrada.AutoSize = true;
            lblHoraEntrada.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblHoraEntrada.ForeColor = SystemColors.ControlText;
            lblHoraEntrada.Location = new Point(54, 148);
            lblHoraEntrada.Name = "lblHoraEntrada";
            lblHoraEntrada.Size = new Size(89, 17);
            lblHoraEntrada.TabIndex = 8;
            lblHoraEntrada.Text = "Hora Entrada";
            // 
            // lblDataEntrada
            // 
            lblDataEntrada.AutoSize = true;
            lblDataEntrada.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblDataEntrada.ForeColor = SystemColors.ControlText;
            lblDataEntrada.Location = new Point(37, 102);
            lblDataEntrada.Name = "lblDataEntrada";
            lblDataEntrada.Size = new Size(106, 17);
            lblDataEntrada.TabIndex = 7;
            lblDataEntrada.Text = "Data de Entrada";
            // 
            // txtVagaSelecionada
            // 
            txtVagaSelecionada.Location = new Point(172, 42);
            txtVagaSelecionada.Name = "txtVagaSelecionada";
            txtVagaSelecionada.Size = new Size(213, 33);
            txtVagaSelecionada.TabIndex = 6;
            // 
            // lblVagaSelecionada
            // 
            lblVagaSelecionada.AutoSize = true;
            lblVagaSelecionada.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblVagaSelecionada.ForeColor = SystemColors.ControlText;
            lblVagaSelecionada.Location = new Point(37, 51);
            lblVagaSelecionada.Name = "lblVagaSelecionada";
            lblVagaSelecionada.Size = new Size(112, 17);
            lblVagaSelecionada.TabIndex = 5;
            lblVagaSelecionada.Text = "Vaga Selecionada";
            // 
            // btnRegistrarEntrada
            // 
            btnRegistrarEntrada.BackColor = Color.ForestGreen;
            btnRegistrarEntrada.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnRegistrarEntrada.ForeColor = SystemColors.ButtonHighlight;
            btnRegistrarEntrada.Image = (Image)resources.GetObject("btnRegistrarEntrada.Image");
            btnRegistrarEntrada.ImageAlign = ContentAlignment.MiddleLeft;
            btnRegistrarEntrada.Location = new Point(424, 398);
            btnRegistrarEntrada.Name = "btnRegistrarEntrada";
            btnRegistrarEntrada.Size = new Size(177, 40);
            btnRegistrarEntrada.TabIndex = 13;
            btnRegistrarEntrada.Text = "Registrar Entrada";
            btnRegistrarEntrada.TextAlign = ContentAlignment.MiddleRight;
            btnRegistrarEntrada.UseVisualStyleBackColor = false;
            btnRegistrarEntrada.Click += btnRegistrarEntrada_Click;
            // 
            // btnCancelar
            // 
            btnCancelar.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnCancelar.Image = (Image)resources.GetObject("btnCancelar.Image");
            btnCancelar.ImageAlign = ContentAlignment.MiddleLeft;
            btnCancelar.Location = new Point(607, 398);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(109, 40);
            btnCancelar.TabIndex = 14;
            btnCancelar.Text = "Cancelar";
            btnCancelar.TextAlign = ContentAlignment.MiddleRight;
            btnCancelar.UseVisualStyleBackColor = true;
            // 
            // frmRegistrarEntrada
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Control;
            ClientSize = new Size(800, 450);
            Controls.Add(btnCancelar);
            Controls.Add(btnRegistrarEntrada);
            Controls.Add(grpMovimentacao);
            Controls.Add(grpDadosVeiculo);
            Controls.Add(grpBuscarVeiculo);
            Controls.Add(pnlCabecalho);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "frmRegistrarEntrada";
            Text = "RegistrarEntrada";
            Load += frmRegistrarEntrada_Load;
            pnlCabecalho.ResumeLayout(false);
            pnlCabecalho.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picLogoCabecalho).EndInit();
            grpBuscarVeiculo.ResumeLayout(false);
            grpBuscarVeiculo.PerformLayout();
            grpDadosVeiculo.ResumeLayout(false);
            grpDadosVeiculo.PerformLayout();
            grpMovimentacao.ResumeLayout(false);
            grpMovimentacao.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlCabecalho;
        private Label lblTitulo;
        private Label lblcabecalho;
        private Label lblSubtitulo;
        private Label label4;
        private Label label3;
        private GroupBox grpBuscarVeiculo;
        private Label label1;
        private Button btnBuscarPorPlaca;
        private MaskedTextBox mskPlacaVeiculo;
        private GroupBox grpDadosVeiculo;
        private Label lblCliente;
        private GroupBox grpMovimentacao;
        private MaskedTextBox txtVagaSelecionada;
        private Label lblVagaSelecionada;
        private Label label2;
        private TextBox txtCorModelo;
        private TextBox txtNomeCliente;
        private Label lblHoraEntrada;
        private Label lblDataEntrada;
        private DateTimePicker dtInfoDtEntrada;
        private DateTimePicker dtInfoHrEntrada;
        private Button btnRegistrarEntrada;
        private Button btnCancelar;
        private PictureBox picLogoCabecalho;
    }
}