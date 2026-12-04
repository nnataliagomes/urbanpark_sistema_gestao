namespace FormUrbanPark
{
    partial class FrmMenu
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmMenu));
            pnlCabecalho = new Panel();
            lblcabecalho = new Label();
            picLogoCabecalho = new PictureBox();
            lblSubtitulo2 = new Label();
            label3 = new Label();
            lblTitulo2 = new Label();
            grpMenu = new GroupBox();
            btnConferirVaga = new Button();
            btnCadastrarVeiculo = new Button();
            btnCadastrarCliente = new Button();
            pnlCabecalho.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picLogoCabecalho).BeginInit();
            grpMenu.SuspendLayout();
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
            pnlCabecalho.Location = new Point(0, 0);
            pnlCabecalho.Name = "pnlCabecalho";
            pnlCabecalho.Size = new Size(835, 70);
            pnlCabecalho.TabIndex = 3;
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
            lblSubtitulo2.Size = new Size(79, 17);
            lblSubtitulo2.TabIndex = 2;
            lblSubtitulo2.Text = " Inteligente";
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
            lblTitulo2.Location = new Point(325, 8);
            lblTitulo2.Name = "lblTitulo2";
            lblTitulo2.Size = new Size(222, 37);
            lblTitulo2.TabIndex = 1;
            lblTitulo2.Text = "Estacionamento";
            // 
            // grpMenu
            // 
            grpMenu.Controls.Add(btnConferirVaga);
            grpMenu.Controls.Add(btnCadastrarVeiculo);
            grpMenu.Controls.Add(btnCadastrarCliente);
            grpMenu.Font = new Font("Segoe UI Semibold", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            grpMenu.Location = new Point(12, 76);
            grpMenu.Name = "grpMenu";
            grpMenu.Size = new Size(782, 362);
            grpMenu.TabIndex = 4;
            grpMenu.TabStop = false;
            grpMenu.Text = "MENU";
            // 
            // btnConferirVaga
            // 
            btnConferirVaga.Location = new Point(573, 70);
            btnConferirVaga.Name = "btnConferirVaga";
            btnConferirVaga.Size = new Size(178, 223);
            btnConferirVaga.TabIndex = 2;
            btnConferirVaga.Text = "Conferir Vagas";
            btnConferirVaga.UseVisualStyleBackColor = true;
            // 
            // btnCadastrarVeiculo
            // 
            btnCadastrarVeiculo.Location = new Point(301, 70);
            btnCadastrarVeiculo.Name = "btnCadastrarVeiculo";
            btnCadastrarVeiculo.Size = new Size(178, 223);
            btnCadastrarVeiculo.TabIndex = 1;
            btnCadastrarVeiculo.Text = "Cadastrar Veículo";
            btnCadastrarVeiculo.UseVisualStyleBackColor = true;
            // 
            // btnCadastrarCliente
            // 
            btnCadastrarCliente.ImageAlign = ContentAlignment.TopCenter;
            btnCadastrarCliente.Location = new Point(26, 70);
            btnCadastrarCliente.Name = "btnCadastrarCliente";
            btnCadastrarCliente.Size = new Size(178, 223);
            btnCadastrarCliente.TabIndex = 0;
            btnCadastrarCliente.Text = "Cadastrar Cliente";
            btnCadastrarCliente.UseVisualStyleBackColor = true;
            // 
            // FrmMenu
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(grpMenu);
            Controls.Add(pnlCabecalho);
            Name = "FrmMenu";
            Text = "FrmMenu";
            pnlCabecalho.ResumeLayout(false);
            pnlCabecalho.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picLogoCabecalho).EndInit();
            grpMenu.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlCabecalho;
        private Label lblcabecalho;
        private PictureBox picLogoCabecalho;
        private Label lblSubtitulo2;
        private Label label3;
        private Label lblTitulo2;
        private GroupBox grpMenu;
        private Button btnConferirVaga;
        private Button btnCadastrarVeiculo;
        private Button btnCadastrarCliente;
    }
}