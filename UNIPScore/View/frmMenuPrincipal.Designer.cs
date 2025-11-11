namespace UNIPScore.View
{
    partial class frmMenuPrincipal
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmMenuPrincipal));
            panel1 = new Panel();
            lblRADoAluno = new Label();
            lblNota = new Label();
            label1 = new Label();
            lblRA = new Label();
            flowLayoutPanel1 = new FlowLayoutPanel();
            btnEditar = new Button();
            btnInserir = new Button();
            btnStatus = new Button();
            btnNotaNecessaria = new Button();
            btnRelatorio = new Button();
            btnConfig = new Button();
            btnSair = new Button();
            panel2 = new Panel();
            pictureBox1 = new PictureBox();
            panel1.SuspendLayout();
            flowLayoutPanel1.SuspendLayout();
            panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Controls.Add(lblRADoAluno);
            panel1.Controls.Add(lblNota);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(lblRA);
            panel1.Controls.Add(flowLayoutPanel1);
            panel1.Dock = DockStyle.Left;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(250, 473);
            panel1.TabIndex = 0;
            // 
            // lblRADoAluno
            // 
            lblRADoAluno.AutoSize = true;
            lblRADoAluno.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold);
            lblRADoAluno.ForeColor = Color.White;
            lblRADoAluno.Location = new Point(57, 9);
            lblRADoAluno.Name = "lblRADoAluno";
            lblRADoAluno.Size = new Size(104, 25);
            lblRADoAluno.TabIndex = 4;
            lblRADoAluno.Text = "RANumero";
            // 
            // lblNota
            // 
            lblNota.AutoSize = true;
            lblNota.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold);
            lblNota.ForeColor = Color.White;
            lblNota.Location = new Point(185, 34);
            lblNota.Name = "lblNota";
            lblNota.Size = new Size(22, 25);
            lblNota.TabIndex = 3;
            lblNota.Text = "0";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold);
            label1.ForeColor = Color.White;
            label1.Location = new Point(12, 34);
            label1.Name = "label1";
            label1.Size = new Size(167, 25);
            label1.TabIndex = 2;
            label1.Text = "Nota do Semestre:";
            // 
            // lblRA
            // 
            lblRA.AutoSize = true;
            lblRA.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold);
            lblRA.ForeColor = Color.White;
            lblRA.Location = new Point(12, 9);
            lblRA.Name = "lblRA";
            lblRA.Size = new Size(39, 25);
            lblRA.TabIndex = 1;
            lblRA.Text = "RA:";
            // 
            // flowLayoutPanel1
            // 
            flowLayoutPanel1.Controls.Add(btnEditar);
            flowLayoutPanel1.Controls.Add(btnInserir);
            flowLayoutPanel1.Controls.Add(btnStatus);
            flowLayoutPanel1.Controls.Add(btnNotaNecessaria);
            flowLayoutPanel1.Controls.Add(btnRelatorio);
            flowLayoutPanel1.Controls.Add(btnConfig);
            flowLayoutPanel1.Controls.Add(btnSair);
            flowLayoutPanel1.Dock = DockStyle.Bottom;
            flowLayoutPanel1.Location = new Point(0, 62);
            flowLayoutPanel1.Name = "flowLayoutPanel1";
            flowLayoutPanel1.Size = new Size(250, 411);
            flowLayoutPanel1.TabIndex = 0;
            // 
            // btnEditar
            // 
            btnEditar.BackColor = Color.FromArgb(255, 210, 0);
            btnEditar.FlatAppearance.BorderSize = 0;
            btnEditar.FlatStyle = FlatStyle.Flat;
            btnEditar.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnEditar.ForeColor = Color.Black;
            btnEditar.Location = new Point(3, 3);
            btnEditar.Name = "btnEditar";
            btnEditar.Size = new Size(244, 50);
            btnEditar.TabIndex = 7;
            btnEditar.Text = "Editar";
            btnEditar.UseVisualStyleBackColor = false;
            btnEditar.Click += btnEditar_Click;
            // 
            // btnInserir
            // 
            btnInserir.BackColor = Color.FromArgb(255, 210, 0);
            btnInserir.FlatAppearance.BorderSize = 0;
            btnInserir.FlatStyle = FlatStyle.Flat;
            btnInserir.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnInserir.ForeColor = Color.Black;
            btnInserir.Location = new Point(3, 59);
            btnInserir.Name = "btnInserir";
            btnInserir.Size = new Size(244, 50);
            btnInserir.TabIndex = 6;
            btnInserir.Text = "Inserir";
            btnInserir.UseVisualStyleBackColor = false;
            btnInserir.Click += btnInserir_Click;
            // 
            // btnStatus
            // 
            btnStatus.BackColor = Color.FromArgb(255, 210, 0);
            btnStatus.FlatAppearance.BorderSize = 0;
            btnStatus.FlatStyle = FlatStyle.Flat;
            btnStatus.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnStatus.ForeColor = Color.Black;
            btnStatus.Location = new Point(3, 115);
            btnStatus.Name = "btnStatus";
            btnStatus.Size = new Size(244, 50);
            btnStatus.TabIndex = 8;
            btnStatus.Text = "Status";
            btnStatus.UseVisualStyleBackColor = false;
            btnStatus.Click += btnStatus_Click;
            // 
            // btnNotaNecessaria
            // 
            btnNotaNecessaria.BackColor = Color.FromArgb(255, 210, 0);
            btnNotaNecessaria.FlatAppearance.BorderSize = 0;
            btnNotaNecessaria.FlatStyle = FlatStyle.Flat;
            btnNotaNecessaria.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnNotaNecessaria.ForeColor = Color.Black;
            btnNotaNecessaria.Location = new Point(3, 171);
            btnNotaNecessaria.Name = "btnNotaNecessaria";
            btnNotaNecessaria.Size = new Size(244, 50);
            btnNotaNecessaria.TabIndex = 12;
            btnNotaNecessaria.Text = "Nota Necessária";
            btnNotaNecessaria.UseVisualStyleBackColor = false;
            btnNotaNecessaria.Click += btnNotaNecessaria_Click;
            // 
            // btnRelatorio
            // 
            btnRelatorio.BackColor = Color.FromArgb(255, 210, 0);
            btnRelatorio.FlatAppearance.BorderSize = 0;
            btnRelatorio.FlatStyle = FlatStyle.Flat;
            btnRelatorio.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnRelatorio.ForeColor = Color.Black;
            btnRelatorio.Location = new Point(3, 227);
            btnRelatorio.Name = "btnRelatorio";
            btnRelatorio.Size = new Size(244, 50);
            btnRelatorio.TabIndex = 9;
            btnRelatorio.Text = "Relatório";
            btnRelatorio.UseVisualStyleBackColor = false;
            btnRelatorio.Click += btnRelatorio_Click;
            // 
            // btnConfig
            // 
            btnConfig.BackColor = Color.FromArgb(255, 210, 0);
            btnConfig.FlatAppearance.BorderSize = 0;
            btnConfig.FlatStyle = FlatStyle.Flat;
            btnConfig.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnConfig.ForeColor = Color.Black;
            btnConfig.Location = new Point(3, 283);
            btnConfig.Name = "btnConfig";
            btnConfig.Size = new Size(244, 50);
            btnConfig.TabIndex = 10;
            btnConfig.Text = "Configuração";
            btnConfig.UseVisualStyleBackColor = false;
            btnConfig.Click += btnConfig_Click;
            // 
            // btnSair
            // 
            btnSair.BackColor = Color.FromArgb(255, 210, 0);
            btnSair.FlatAppearance.BorderSize = 0;
            btnSair.FlatStyle = FlatStyle.Flat;
            btnSair.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSair.ForeColor = Color.Black;
            btnSair.Location = new Point(3, 339);
            btnSair.Name = "btnSair";
            btnSair.Size = new Size(244, 50);
            btnSair.TabIndex = 11;
            btnSair.Text = "Sair";
            btnSair.UseVisualStyleBackColor = false;
            btnSair.Click += btnSair_Click;
            // 
            // panel2
            // 
            panel2.Controls.Add(pictureBox1);
            panel2.Dock = DockStyle.Fill;
            panel2.Location = new Point(250, 0);
            panel2.Name = "panel2";
            panel2.Size = new Size(550, 473);
            panel2.TabIndex = 1;
            // 
            // pictureBox1
            // 
            pictureBox1.Dock = DockStyle.Fill;
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(0, 0);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(550, 473);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 1;
            pictureBox1.TabStop = false;
            // 
            // frmMenuPrincipal
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(0, 39, 118);
            ClientSize = new Size(800, 473);
            Controls.Add(panel2);
            Controls.Add(panel1);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            Icon = (Icon)resources.GetObject("$this.Icon");
            MaximizeBox = false;
            Name = "frmMenuPrincipal";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "UNIPSCORE";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            flowLayoutPanel1.ResumeLayout(false);
            panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Panel panel2;
        private FlowLayoutPanel flowLayoutPanel1;
        private Button btnInserir;
        private PictureBox pictureBox1;
        private Button btnEditar;
        private Button btnStatus;
        private Button btnRelatorio;
        private Button btnConfig;
        private Button btnSair;
        private Label lblRA;
        private Label label1;
        private Label lblNota;
        private Label lblRADoAluno;
        private Button btnNotaNecessaria;
    }
}