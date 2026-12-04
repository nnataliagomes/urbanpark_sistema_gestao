namespace FormUrbanPark
{
    partial class FrmCadastroCliente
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmCadastroCliente));
            pnlCabecalho = new Panel();
            lblcabecalho = new Label();
            picLogoCabecalho = new PictureBox();
            lblSubtitulo2 = new Label();
            label3 = new Label();
            lblTitulo2 = new Label();
            grpDadosCliente = new GroupBox();
            btnCancelar = new Button();
            btnRegistrarCliente = new Button();
            label1 = new Label();
            dtCadastroCliente = new DateTimePicker();
            lblEmailCliente = new Label();
            lblCpfCliente = new Label();
            lblTelefoneCliente = new Label();
            lblNomeCliente = new Label();
            txtEmailCliente = new TextBox();
            txtTelefoneCliente = new TextBox();
            txtCpfCliente = new TextBox();
            txtNomeCliente = new TextBox();
            pnlCabecalho.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picLogoCabecalho).BeginInit();
            grpDadosCliente.SuspendLayout();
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
            pnlCabecalho.Size = new Size(835, 75);
            pnlCabecalho.TabIndex = 2;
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
            lblSubtitulo2.Size = new Size(226, 17);
            lblSubtitulo2.TabIndex = 2;
            lblSubtitulo2.Text = "Cadastro de informações do cliente";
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
            lblTitulo2.Size = new Size(231, 37);
            lblTitulo2.TabIndex = 1;
            lblTitulo2.Text = "Registrar Cliente";
            // 
            // grpDadosCliente
            // 
            grpDadosCliente.Controls.Add(btnCancelar);
            grpDadosCliente.Controls.Add(btnRegistrarCliente);
            grpDadosCliente.Controls.Add(label1);
            grpDadosCliente.Controls.Add(dtCadastroCliente);
            grpDadosCliente.Controls.Add(lblEmailCliente);
            grpDadosCliente.Controls.Add(lblCpfCliente);
            grpDadosCliente.Controls.Add(lblTelefoneCliente);
            grpDadosCliente.Controls.Add(lblNomeCliente);
            grpDadosCliente.Controls.Add(txtEmailCliente);
            grpDadosCliente.Controls.Add(txtTelefoneCliente);
            grpDadosCliente.Controls.Add(txtCpfCliente);
            grpDadosCliente.Controls.Add(txtNomeCliente);
            grpDadosCliente.Font = new Font("Segoe UI Semibold", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            grpDadosCliente.Location = new Point(12, 93);
            grpDadosCliente.Name = "grpDadosCliente";
            grpDadosCliente.Size = new Size(776, 352);
            grpDadosCliente.TabIndex = 3;
            grpDadosCliente.TabStop = false;
            grpDadosCliente.Text = "Cadastro do Cliente";
            // 
            // btnCancelar
            // 
            btnCancelar.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnCancelar.Image = (Image)resources.GetObject("btnCancelar.Image");
            btnCancelar.ImageAlign = ContentAlignment.MiddleLeft;
            btnCancelar.Location = new Point(661, 305);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(107, 40);
            btnCancelar.TabIndex = 15;
            btnCancelar.Text = "Cancelar";
            btnCancelar.TextAlign = ContentAlignment.MiddleRight;
            btnCancelar.UseVisualStyleBackColor = true;
            // 
            // btnRegistrarCliente
            // 
            btnRegistrarCliente.BackColor = Color.ForestGreen;
            btnRegistrarCliente.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnRegistrarCliente.ForeColor = SystemColors.ButtonHighlight;
            btnRegistrarCliente.Image = (Image)resources.GetObject("btnRegistrarCliente.Image");
            btnRegistrarCliente.ImageAlign = ContentAlignment.MiddleLeft;
            btnRegistrarCliente.Location = new Point(469, 305);
            btnRegistrarCliente.Name = "btnRegistrarCliente";
            btnRegistrarCliente.Size = new Size(162, 40);
            btnRegistrarCliente.TabIndex = 14;
            btnRegistrarCliente.Text = "Registrar Cliente";
            btnRegistrarCliente.TextAlign = ContentAlignment.MiddleRight;
            btnRegistrarCliente.UseVisualStyleBackColor = false;
            btnRegistrarCliente.Click += btnRegistrarCliente_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(342, 199);
            label1.Name = "label1";
            label1.Size = new Size(134, 25);
            label1.TabIndex = 9;
            label1.Text = "Data Cadastro";
            // 
            // dtCadastroCliente
            // 
            dtCadastroCliente.Format = DateTimePickerFormat.Short;
            dtCadastroCliente.Location = new Point(512, 191);
            dtCadastroCliente.Name = "dtCadastroCliente";
            dtCadastroCliente.Size = new Size(200, 33);
            dtCadastroCliente.TabIndex = 8;
            dtCadastroCliente.Value = new DateTime(2026, 12, 4, 10, 24, 34, 0);
            // 
            // lblEmailCliente
            // 
            lblEmailCliente.AutoSize = true;
            lblEmailCliente.Location = new Point(492, 112);
            lblEmailCliente.Name = "lblEmailCliente";
            lblEmailCliente.Size = new Size(59, 25);
            lblEmailCliente.TabIndex = 7;
            lblEmailCliente.Text = "Email";
            // 
            // lblCpfCliente
            // 
            lblCpfCliente.AutoSize = true;
            lblCpfCliente.Location = new Point(521, 45);
            lblCpfCliente.Name = "lblCpfCliente";
            lblCpfCliente.Size = new Size(45, 25);
            lblCpfCliente.TabIndex = 6;
            lblCpfCliente.Text = "CPF";
            // 
            // lblTelefoneCliente
            // 
            lblTelefoneCliente.AutoSize = true;
            lblTelefoneCliente.Location = new Point(174, 107);
            lblTelefoneCliente.Name = "lblTelefoneCliente";
            lblTelefoneCliente.Size = new Size(84, 25);
            lblTelefoneCliente.TabIndex = 5;
            lblTelefoneCliente.Text = "Telefone";
            // 
            // lblNomeCliente
            // 
            lblNomeCliente.AutoSize = true;
            lblNomeCliente.Location = new Point(193, 32);
            lblNomeCliente.Name = "lblNomeCliente";
            lblNomeCliente.Size = new Size(65, 25);
            lblNomeCliente.TabIndex = 4;
            lblNomeCliente.Text = "Nome";
            // 
            // txtEmailCliente
            // 
            txtEmailCliente.Location = new Point(602, 104);
            txtEmailCliente.Name = "txtEmailCliente";
            txtEmailCliente.Size = new Size(100, 33);
            txtEmailCliente.TabIndex = 3;
            // 
            // txtTelefoneCliente
            // 
            txtTelefoneCliente.Location = new Point(284, 104);
            txtTelefoneCliente.Name = "txtTelefoneCliente";
            txtTelefoneCliente.Size = new Size(100, 33);
            txtTelefoneCliente.TabIndex = 2;
            // 
            // txtCpfCliente
            // 
            txtCpfCliente.Location = new Point(602, 37);
            txtCpfCliente.Name = "txtCpfCliente";
            txtCpfCliente.Size = new Size(100, 33);
            txtCpfCliente.TabIndex = 1;
            // 
            // txtNomeCliente
            // 
            txtNomeCliente.Location = new Point(284, 32);
            txtNomeCliente.Name = "txtNomeCliente";
            txtNomeCliente.Size = new Size(100, 33);
            txtNomeCliente.TabIndex = 0;
            // 
            // FrmCadastroCliente
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(grpDadosCliente);
            Controls.Add(pnlCabecalho);
            Name = "FrmCadastroCliente";
            Text = "FrmCadastroCliente";
            pnlCabecalho.ResumeLayout(false);
            pnlCabecalho.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picLogoCabecalho).EndInit();
            grpDadosCliente.ResumeLayout(false);
            grpDadosCliente.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlCabecalho;
        private Label lblcabecalho;
        private PictureBox picLogoCabecalho;
        private Label lblSubtitulo2;
        private Label label3;
        private Label lblTitulo2;
        private GroupBox grpDadosCliente;
        private Label lblEmailCliente;
        private Label lblCpfCliente;
        private Label lblTelefoneCliente;
        private Label lblNomeCliente;
        private TextBox txtEmailCliente;
        private TextBox txtTelefoneCliente;
        private TextBox txtCpfCliente;
        private TextBox txtNomeCliente;
        private DateTimePicker dtCadastroCliente;
        private Label label1;
        private Button btnCancelar;
        private Button btnRegistrarCliente;
    }
}