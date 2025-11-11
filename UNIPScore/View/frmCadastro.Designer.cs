namespace UNIPScore.View
{
    partial class frmCadastro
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmCadastro));
            btnSair = new Button();
            cBoxMostrarSenha = new CheckBox();
            btnEntrar = new Button();
            txtSenha = new TextBox();
            label3 = new Label();
            txtRA = new TextBox();
            label2 = new Label();
            label1 = new Label();
            txtNome = new TextBox();
            label4 = new Label();
            txtSenhaNovamente = new TextBox();
            label5 = new Label();
            SuspendLayout();
            // 
            // btnSair
            // 
            btnSair.BackColor = Color.FromArgb(255, 210, 0);
            btnSair.FlatAppearance.BorderSize = 0;
            btnSair.FlatStyle = FlatStyle.Flat;
            btnSair.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSair.ForeColor = Color.Black;
            btnSair.Location = new Point(120, 432);
            btnSair.Name = "btnSair";
            btnSair.Size = new Size(160, 50);
            btnSair.TabIndex = 18;
            btnSair.Text = "Sair";
            btnSair.UseVisualStyleBackColor = false;
            btnSair.Click += btnSair_Click;
            // 
            // cBoxMostrarSenha
            // 
            cBoxMostrarSenha.AutoSize = true;
            cBoxMostrarSenha.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            cBoxMostrarSenha.ForeColor = Color.FromArgb(179, 179, 179);
            cBoxMostrarSenha.Location = new Point(128, 343);
            cBoxMostrarSenha.Name = "cBoxMostrarSenha";
            cBoxMostrarSenha.Size = new Size(144, 27);
            cBoxMostrarSenha.TabIndex = 16;
            cBoxMostrarSenha.Text = "Mostrar Senha";
            cBoxMostrarSenha.UseVisualStyleBackColor = true;
            cBoxMostrarSenha.CheckedChanged += cBoxMostrarSenha_CheckedChanged;
            // 
            // btnEntrar
            // 
            btnEntrar.BackColor = Color.FromArgb(255, 210, 0);
            btnEntrar.FlatAppearance.BorderSize = 0;
            btnEntrar.FlatStyle = FlatStyle.Flat;
            btnEntrar.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnEntrar.ForeColor = Color.Black;
            btnEntrar.Location = new Point(120, 376);
            btnEntrar.Name = "btnEntrar";
            btnEntrar.Size = new Size(160, 50);
            btnEntrar.TabIndex = 15;
            btnEntrar.Text = "Entrar";
            btnEntrar.UseVisualStyleBackColor = false;
            btnEntrar.Click += btnEntrar_Click;
            // 
            // txtSenha
            // 
            txtSenha.BackColor = Color.White;
            txtSenha.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtSenha.Location = new Point(110, 233);
            txtSenha.MaxLength = 30;
            txtSenha.Name = "txtSenha";
            txtSenha.PlaceholderText = "Senha";
            txtSenha.Size = new Size(180, 31);
            txtSenha.TabIndex = 14;
            txtSenha.UseSystemPasswordChar = true;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI Semibold", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.FromArgb(179, 179, 179);
            label3.Location = new Point(110, 199);
            label3.Name = "label3";
            label3.Size = new Size(83, 31);
            label3.TabIndex = 13;
            label3.Text = "Senha:";
            // 
            // txtRA
            // 
            txtRA.BackColor = Color.White;
            txtRA.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtRA.Location = new Point(110, 165);
            txtRA.MaxLength = 7;
            txtRA.Name = "txtRA";
            txtRA.PlaceholderText = "RA";
            txtRA.Size = new Size(180, 31);
            txtRA.TabIndex = 12;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI Semibold", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.FromArgb(179, 179, 179);
            label2.Location = new Point(110, 131);
            label2.Name = "label2";
            label2.Size = new Size(49, 31);
            label2.TabIndex = 11;
            label2.Text = "RA:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.White;
            label1.Location = new Point(60, 9);
            label1.Name = "label1";
            label1.Size = new Size(280, 38);
            label1.TabIndex = 10;
            label1.Text = "Efetue Seu Cadastro";
            // 
            // txtNome
            // 
            txtNome.BackColor = Color.White;
            txtNome.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtNome.Location = new Point(110, 97);
            txtNome.MaxLength = 70;
            txtNome.Name = "txtNome";
            txtNome.PlaceholderText = "Nome";
            txtNome.Size = new Size(180, 31);
            txtNome.TabIndex = 20;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI Semibold", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.ForeColor = Color.FromArgb(179, 179, 179);
            label4.Location = new Point(105, 63);
            label4.Name = "label4";
            label4.Size = new Size(84, 31);
            label4.TabIndex = 19;
            label4.Text = "Nome:";
            // 
            // txtSenhaNovamente
            // 
            txtSenhaNovamente.BackColor = Color.White;
            txtSenhaNovamente.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtSenhaNovamente.Location = new Point(110, 301);
            txtSenhaNovamente.MaxLength = 30;
            txtSenhaNovamente.Name = "txtSenhaNovamente";
            txtSenhaNovamente.PlaceholderText = "Senha ";
            txtSenhaNovamente.Size = new Size(180, 31);
            txtSenhaNovamente.TabIndex = 22;
            txtSenhaNovamente.UseSystemPasswordChar = true;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI Semibold", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.ForeColor = Color.FromArgb(179, 179, 179);
            label5.Location = new Point(105, 267);
            label5.Name = "label5";
            label5.Size = new Size(191, 31);
            label5.TabIndex = 21;
            label5.Text = "Confirmar senha:";
            // 
            // frmCadastro
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(0, 39, 118);
            ClientSize = new Size(400, 504);
            Controls.Add(txtSenhaNovamente);
            Controls.Add(label5);
            Controls.Add(txtNome);
            Controls.Add(label4);
            Controls.Add(btnSair);
            Controls.Add(cBoxMostrarSenha);
            Controls.Add(btnEntrar);
            Controls.Add(txtSenha);
            Controls.Add(label3);
            Controls.Add(txtRA);
            Controls.Add(label2);
            Controls.Add(label1);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            Icon = (Icon)resources.GetObject("$this.Icon");
            MaximizeBox = false;
            Name = "frmCadastro";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "UNIPSCORE";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnSair;
        private CheckBox cBoxMostrarSenha;
        private Button btnEntrar;
        private TextBox txtSenha;
        private Label label3;
        private TextBox txtRA;
        private Label label2;
        private Label label1;
        private TextBox txtNome;
        private Label label4;
        private TextBox txtSenhaNovamente;
        private Label label5;
    }
}