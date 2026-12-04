namespace FormUrbanPark
{
    partial class FrmCadastroVeiculo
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmCadastroVeiculo));
            pnlCabecalho = new Panel();
            lblcabecalho = new Label();
            picLogoCabecalho = new PictureBox();
            lblSubtitulo2 = new Label();
            label3 = new Label();
            lblTitulo2 = new Label();
            lblModeloVeiculo = new Label();
            lblPlacaVeiculo = new Label();
            lblCorVeiculo = new Label();
            txtPlacaVeiculo = new TextBox();
            txtModeloVeiculo = new TextBox();
            txtCorVeiculo = new TextBox();
            btnCancelar = new Button();
            btnRegistrarVeiculo = new Button();
            grpRegistrarVeiculo = new GroupBox();
            pnlCabecalho.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picLogoCabecalho).BeginInit();
            grpRegistrarVeiculo.SuspendLayout();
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
            pnlCabecalho.Location = new Point(-1, -1);
            pnlCabecalho.Name = "pnlCabecalho";
            pnlCabecalho.Size = new Size(835, 73);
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
            lblSubtitulo2.Size = new Size(230, 17);
            lblSubtitulo2.TabIndex = 2;
            lblSubtitulo2.Text = "Cadastro de informações do Veículo";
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
            lblTitulo2.Size = new Size(234, 37);
            lblTitulo2.TabIndex = 1;
            lblTitulo2.Text = "Registrar Veículo";
            // 
            // lblModeloVeiculo
            // 
            lblModeloVeiculo.AutoSize = true;
            lblModeloVeiculo.Location = new Point(307, 113);
            lblModeloVeiculo.Name = "lblModeloVeiculo";
            lblModeloVeiculo.Size = new Size(78, 25);
            lblModeloVeiculo.TabIndex = 12;
            lblModeloVeiculo.Text = "Modelo";
            // 
            // lblPlacaVeiculo
            // 
            lblPlacaVeiculo.AutoSize = true;
            lblPlacaVeiculo.Location = new Point(39, 189);
            lblPlacaVeiculo.Name = "lblPlacaVeiculo";
            lblPlacaVeiculo.Size = new Size(57, 25);
            lblPlacaVeiculo.TabIndex = 11;
            lblPlacaVeiculo.Text = "Placa";
            // 
            // lblCorVeiculo
            // 
            lblCorVeiculo.AutoSize = true;
            lblCorVeiculo.Location = new Point(39, 108);
            lblCorVeiculo.Name = "lblCorVeiculo";
            lblCorVeiculo.Size = new Size(42, 25);
            lblCorVeiculo.TabIndex = 10;
            lblCorVeiculo.Text = "Cor";
            // 
            // txtPlacaVeiculo
            // 
            txtPlacaVeiculo.Location = new Point(130, 186);
            txtPlacaVeiculo.Name = "txtPlacaVeiculo";
            txtPlacaVeiculo.Size = new Size(100, 33);
            txtPlacaVeiculo.TabIndex = 9;
            // 
            // txtModeloVeiculo
            // 
            txtModeloVeiculo.Location = new Point(423, 110);
            txtModeloVeiculo.Name = "txtModeloVeiculo";
            txtModeloVeiculo.Size = new Size(100, 33);
            txtModeloVeiculo.TabIndex = 8;
            // 
            // txtCorVeiculo
            // 
            txtCorVeiculo.Location = new Point(108, 105);
            txtCorVeiculo.Name = "txtCorVeiculo";
            txtCorVeiculo.Size = new Size(100, 33);
            txtCorVeiculo.TabIndex = 7;
            // 
            // btnCancelar
            // 
            btnCancelar.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnCancelar.Image = (Image)resources.GetObject("btnCancelar.Image");
            btnCancelar.ImageAlign = ContentAlignment.MiddleLeft;
            btnCancelar.Location = new Point(658, 296);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(104, 40);
            btnCancelar.TabIndex = 17;
            btnCancelar.Text = "Cancelar";
            btnCancelar.TextAlign = ContentAlignment.MiddleRight;
            btnCancelar.UseVisualStyleBackColor = true;
            // 
            // btnRegistrarVeiculo
            // 
            btnRegistrarVeiculo.BackColor = Color.ForestGreen;
            btnRegistrarVeiculo.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnRegistrarVeiculo.ForeColor = SystemColors.ButtonHighlight;
            btnRegistrarVeiculo.Image = (Image)resources.GetObject("btnRegistrarVeiculo.Image");
            btnRegistrarVeiculo.ImageAlign = ContentAlignment.MiddleLeft;
            btnRegistrarVeiculo.Location = new Point(448, 296);
            btnRegistrarVeiculo.Name = "btnRegistrarVeiculo";
            btnRegistrarVeiculo.Size = new Size(166, 40);
            btnRegistrarVeiculo.TabIndex = 16;
            btnRegistrarVeiculo.Text = "Registrar Veículo";
            btnRegistrarVeiculo.TextAlign = ContentAlignment.MiddleRight;
            btnRegistrarVeiculo.UseVisualStyleBackColor = false;
            // 
            // grpRegistrarVeiculo
            // 
            grpRegistrarVeiculo.Controls.Add(txtPlacaVeiculo);
            grpRegistrarVeiculo.Controls.Add(btnCancelar);
            grpRegistrarVeiculo.Controls.Add(lblPlacaVeiculo);
            grpRegistrarVeiculo.Controls.Add(btnRegistrarVeiculo);
            grpRegistrarVeiculo.Controls.Add(txtCorVeiculo);
            grpRegistrarVeiculo.Controls.Add(lblModeloVeiculo);
            grpRegistrarVeiculo.Controls.Add(lblCorVeiculo);
            grpRegistrarVeiculo.Controls.Add(txtModeloVeiculo);
            grpRegistrarVeiculo.Font = new Font("Segoe UI Semibold", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            grpRegistrarVeiculo.Location = new Point(12, 92);
            grpRegistrarVeiculo.Name = "grpRegistrarVeiculo";
            grpRegistrarVeiculo.Size = new Size(776, 355);
            grpRegistrarVeiculo.TabIndex = 18;
            grpRegistrarVeiculo.TabStop = false;
            grpRegistrarVeiculo.Text = "Cadastro Veículo";
            // 
            // FrmCadastroVeiculo
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(grpRegistrarVeiculo);
            Controls.Add(pnlCabecalho);
            Name = "FrmCadastroVeiculo";
            Text = "CadastroVeiculo";
            pnlCabecalho.ResumeLayout(false);
            pnlCabecalho.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picLogoCabecalho).EndInit();
            grpRegistrarVeiculo.ResumeLayout(false);
            grpRegistrarVeiculo.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlCabecalho;
        private Label lblcabecalho;
        private PictureBox picLogoCabecalho;
        private Label lblSubtitulo2;
        private Label label3;
        private Label lblTitulo2;
        private Label lblModeloVeiculo;
        private Label lblPlacaVeiculo;
        private Label lblCorVeiculo;
        private TextBox txtPlacaVeiculo;
        private TextBox txtModeloVeiculo;
        private TextBox txtCorVeiculo;
        private Button btnCancelar;
        private Button btnRegistrarVeiculo;
        private GroupBox grpRegistrarVeiculo;
    }
}