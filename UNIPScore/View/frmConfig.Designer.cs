namespace UNIPScore.View
{
    partial class frmConfig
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmConfig));
            btnAlterarSenha = new Button();
            btnAlterarConta = new Button();
            btnAvaliacao = new Button();
            btnSair = new Button();
            label1 = new Label();
            SuspendLayout();
            // 
            // btnAlterarSenha
            // 
            btnAlterarSenha.BackColor = Color.FromArgb(255, 210, 0);
            btnAlterarSenha.FlatAppearance.BorderSize = 0;
            btnAlterarSenha.FlatStyle = FlatStyle.Flat;
            btnAlterarSenha.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAlterarSenha.ForeColor = Color.Black;
            btnAlterarSenha.Location = new Point(43, 60);
            btnAlterarSenha.Name = "btnAlterarSenha";
            btnAlterarSenha.Size = new Size(214, 50);
            btnAlterarSenha.TabIndex = 7;
            btnAlterarSenha.Text = "Alterar Senha";
            btnAlterarSenha.UseVisualStyleBackColor = false;
            btnAlterarSenha.Click += btnAlterarSenha_Click;
            // 
            // btnAlterarConta
            // 
            btnAlterarConta.BackColor = Color.FromArgb(255, 210, 0);
            btnAlterarConta.FlatAppearance.BorderSize = 0;
            btnAlterarConta.FlatStyle = FlatStyle.Flat;
            btnAlterarConta.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAlterarConta.ForeColor = Color.Black;
            btnAlterarConta.Location = new Point(43, 116);
            btnAlterarConta.Name = "btnAlterarConta";
            btnAlterarConta.Size = new Size(214, 50);
            btnAlterarConta.TabIndex = 8;
            btnAlterarConta.Text = "Alterar Conta";
            btnAlterarConta.UseVisualStyleBackColor = false;
            btnAlterarConta.Click += btnAlterarConta_Click;
            // 
            // btnAvaliacao
            // 
            btnAvaliacao.BackColor = Color.FromArgb(255, 210, 0);
            btnAvaliacao.FlatAppearance.BorderSize = 0;
            btnAvaliacao.FlatStyle = FlatStyle.Flat;
            btnAvaliacao.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAvaliacao.ForeColor = Color.Black;
            btnAvaliacao.Location = new Point(43, 172);
            btnAvaliacao.Name = "btnAvaliacao";
            btnAvaliacao.Size = new Size(214, 50);
            btnAvaliacao.TabIndex = 9;
            btnAvaliacao.Text = "Avaliação";
            btnAvaliacao.UseVisualStyleBackColor = false;
            btnAvaliacao.Click += btnAvaliacao_Click;
            // 
            // btnSair
            // 
            btnSair.BackColor = Color.FromArgb(255, 210, 0);
            btnSair.FlatAppearance.BorderSize = 0;
            btnSair.FlatStyle = FlatStyle.Flat;
            btnSair.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSair.ForeColor = Color.Black;
            btnSair.Location = new Point(43, 228);
            btnSair.Name = "btnSair";
            btnSair.Size = new Size(214, 50);
            btnSair.TabIndex = 10;
            btnSair.Text = "Sair";
            btnSair.UseVisualStyleBackColor = false;
            btnSair.Click += btnSair_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.White;
            label1.Location = new Point(54, 9);
            label1.Name = "label1";
            label1.Size = new Size(192, 38);
            label1.TabIndex = 11;
            label1.Text = "Configuração";
            // 
            // frmConfig
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(0, 39, 118);
            ClientSize = new Size(300, 301);
            Controls.Add(label1);
            Controls.Add(btnSair);
            Controls.Add(btnAvaliacao);
            Controls.Add(btnAlterarConta);
            Controls.Add(btnAlterarSenha);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            Icon = (Icon)resources.GetObject("$this.Icon");
            MaximizeBox = false;
            Name = "frmConfig";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "UNIPSCORE";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnAlterarSenha;
        private Button btnAlterarConta;
        private Button btnAvaliacao;
        private Button btnSair;
        private Label label1;
    }
}