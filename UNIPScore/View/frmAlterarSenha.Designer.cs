namespace UNIPScore.View
{
    partial class frmAlterarSenha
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmAlterarSenha));
            txtSenhaNovamente = new TextBox();
            label5 = new Label();
            btnSair = new Button();
            cBoxMostrarSenha = new CheckBox();
            btnAlterar = new Button();
            txtSenha = new TextBox();
            label3 = new Label();
            label1 = new Label();
            label2 = new Label();
            txtSenhaNova = new TextBox();
            SuspendLayout();
            // 
            // txtSenhaNovamente
            // 
            txtSenhaNovamente.BackColor = Color.White;
            txtSenhaNovamente.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtSenhaNovamente.Location = new Point(104, 236);
            txtSenhaNovamente.MaxLength = 30;
            txtSenhaNovamente.Name = "txtSenhaNovamente";
            txtSenhaNovamente.PlaceholderText = "Senha ";
            txtSenhaNovamente.Size = new Size(180, 31);
            txtSenhaNovamente.TabIndex = 34;
            txtSenhaNovamente.UseSystemPasswordChar = true;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI Semibold", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.ForeColor = Color.FromArgb(179, 179, 179);
            label5.Location = new Point(104, 202);
            label5.Name = "label5";
            label5.Size = new Size(191, 31);
            label5.TabIndex = 33;
            label5.Text = "Confirmar senha:";
            // 
            // btnSair
            // 
            btnSair.BackColor = Color.FromArgb(255, 210, 0);
            btnSair.FlatAppearance.BorderSize = 0;
            btnSair.FlatStyle = FlatStyle.Flat;
            btnSair.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSair.ForeColor = Color.Black;
            btnSair.Location = new Point(114, 362);
            btnSair.Name = "btnSair";
            btnSair.Size = new Size(160, 50);
            btnSair.TabIndex = 30;
            btnSair.Text = "Sair";
            btnSair.UseVisualStyleBackColor = false;
            btnSair.Click += btnSair_Click;
            // 
            // cBoxMostrarSenha
            // 
            cBoxMostrarSenha.AutoSize = true;
            cBoxMostrarSenha.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            cBoxMostrarSenha.ForeColor = Color.FromArgb(179, 179, 179);
            cBoxMostrarSenha.Location = new Point(122, 273);
            cBoxMostrarSenha.Name = "cBoxMostrarSenha";
            cBoxMostrarSenha.Size = new Size(144, 27);
            cBoxMostrarSenha.TabIndex = 29;
            cBoxMostrarSenha.Text = "Mostrar Senha";
            cBoxMostrarSenha.UseVisualStyleBackColor = true;
            cBoxMostrarSenha.CheckedChanged += cBoxMostrarSenha_CheckedChanged;
            // 
            // btnAlterar
            // 
            btnAlterar.BackColor = Color.FromArgb(255, 210, 0);
            btnAlterar.FlatAppearance.BorderSize = 0;
            btnAlterar.FlatStyle = FlatStyle.Flat;
            btnAlterar.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAlterar.ForeColor = Color.Black;
            btnAlterar.Location = new Point(114, 306);
            btnAlterar.Name = "btnAlterar";
            btnAlterar.Size = new Size(160, 50);
            btnAlterar.TabIndex = 28;
            btnAlterar.Text = "Alterar";
            btnAlterar.UseVisualStyleBackColor = false;
            btnAlterar.Click += btnAlterar_Click;
            // 
            // txtSenha
            // 
            txtSenha.BackColor = Color.White;
            txtSenha.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtSenha.Location = new Point(104, 100);
            txtSenha.MaxLength = 30;
            txtSenha.Name = "txtSenha";
            txtSenha.PlaceholderText = "Senha";
            txtSenha.Size = new Size(180, 31);
            txtSenha.TabIndex = 27;
            txtSenha.UseSystemPasswordChar = true;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI Semibold", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.FromArgb(179, 179, 179);
            label3.Location = new Point(104, 66);
            label3.Name = "label3";
            label3.Size = new Size(83, 31);
            label3.TabIndex = 26;
            label3.Text = "Senha:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.White;
            label1.Location = new Point(79, 9);
            label1.Name = "label1";
            label1.Size = new Size(241, 38);
            label1.TabIndex = 23;
            label1.Text = "Altere Sua Senha";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI Semibold", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.FromArgb(179, 179, 179);
            label2.Location = new Point(104, 134);
            label2.Name = "label2";
            label2.Size = new Size(145, 31);
            label2.TabIndex = 35;
            label2.Text = "Senha Nova:";
            // 
            // txtSenhaNova
            // 
            txtSenhaNova.BackColor = Color.White;
            txtSenhaNova.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtSenhaNova.Location = new Point(104, 168);
            txtSenhaNova.MaxLength = 30;
            txtSenhaNova.Name = "txtSenhaNova";
            txtSenhaNova.PlaceholderText = "Senha Nova";
            txtSenhaNova.Size = new Size(180, 31);
            txtSenhaNova.TabIndex = 36;
            txtSenhaNova.UseSystemPasswordChar = true;
            // 
            // frmAlterarSenha
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(0, 39, 118);
            ClientSize = new Size(400, 437);
            Controls.Add(txtSenhaNova);
            Controls.Add(label2);
            Controls.Add(txtSenhaNovamente);
            Controls.Add(label5);
            Controls.Add(btnSair);
            Controls.Add(cBoxMostrarSenha);
            Controls.Add(btnAlterar);
            Controls.Add(txtSenha);
            Controls.Add(label3);
            Controls.Add(label1);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            Icon = (Icon)resources.GetObject("$this.Icon");
            MaximizeBox = false;
            Name = "frmAlterarSenha";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "UNIPSCORE";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtSenhaNovamente;
        private Label label5;
        private Button btnSair;
        private CheckBox cBoxMostrarSenha;
        private Button btnAlterar;
        private TextBox txtSenha;
        private Label label3;
        private Label label1;
        private Label label2;
        private TextBox txtSenhaNova;
    }
}