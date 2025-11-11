namespace UNIPScore.View
{
    partial class frmInserirNota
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmInserirNota));
            txtNP1 = new TextBox();
            label3 = new Label();
            txtNomeCurso = new TextBox();
            label2 = new Label();
            label1 = new Label();
            txtNP2 = new TextBox();
            label4 = new Label();
            txtPIM = new TextBox();
            label5 = new Label();
            btnSair = new Button();
            btnSalvar = new Button();
            btnLimpar = new Button();
            AbrirFormPIM = new LinkLabel();
            SuspendLayout();
            // 
            // txtNP1
            // 
            txtNP1.BackColor = Color.White;
            txtNP1.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtNP1.Location = new Point(130, 170);
            txtNP1.MaxLength = 3;
            txtNP1.Name = "txtNP1";
            txtNP1.PlaceholderText = "NP1";
            txtNP1.Size = new Size(140, 31);
            txtNP1.TabIndex = 9;
            txtNP1.TextChanged += txtNP1_TextChanged;
            txtNP1.KeyPress += txtNP1_KeyPress;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI Semibold", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.FromArgb(179, 179, 179);
            label3.Location = new Point(130, 136);
            label3.Name = "label3";
            label3.Size = new Size(60, 31);
            label3.TabIndex = 8;
            label3.Text = "NP1:";
            // 
            // txtNomeCurso
            // 
            txtNomeCurso.BackColor = Color.White;
            txtNomeCurso.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtNomeCurso.Location = new Point(100, 102);
            txtNomeCurso.MaxLength = 20;
            txtNomeCurso.Name = "txtNomeCurso";
            txtNomeCurso.PlaceholderText = "Nome do Curso";
            txtNomeCurso.Size = new Size(200, 31);
            txtNomeCurso.TabIndex = 7;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI Semibold", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.FromArgb(179, 179, 179);
            label2.Location = new Point(100, 68);
            label2.Name = "label2";
            label2.Size = new Size(184, 31);
            label2.TabIndex = 6;
            label2.Text = "Nome do Curso:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.White;
            label1.Location = new Point(85, 9);
            label1.Name = "label1";
            label1.Size = new Size(230, 38);
            label1.TabIndex = 5;
            label1.Text = "Insira Sua Notas";
            // 
            // txtNP2
            // 
            txtNP2.BackColor = Color.White;
            txtNP2.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtNP2.Location = new Point(130, 238);
            txtNP2.MaxLength = 3;
            txtNP2.Name = "txtNP2";
            txtNP2.PlaceholderText = "NP2";
            txtNP2.Size = new Size(140, 31);
            txtNP2.TabIndex = 11;
            txtNP2.KeyPress += txtNP1_KeyPress;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI Semibold", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.ForeColor = Color.FromArgb(179, 179, 179);
            label4.Location = new Point(130, 204);
            label4.Name = "label4";
            label4.Size = new Size(64, 31);
            label4.TabIndex = 10;
            label4.Text = "NP2:";
            // 
            // txtPIM
            // 
            txtPIM.BackColor = Color.White;
            txtPIM.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtPIM.Location = new Point(130, 306);
            txtPIM.MaxLength = 3;
            txtPIM.Name = "txtPIM";
            txtPIM.PlaceholderText = "PIM";
            txtPIM.ReadOnly = true;
            txtPIM.Size = new Size(140, 31);
            txtPIM.TabIndex = 13;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI Semibold", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.ForeColor = Color.FromArgb(179, 179, 179);
            label5.Location = new Point(130, 272);
            label5.Name = "label5";
            label5.Size = new Size(61, 31);
            label5.TabIndex = 12;
            label5.Text = "PIM:";
            // 
            // btnSair
            // 
            btnSair.BackColor = Color.FromArgb(255, 210, 0);
            btnSair.FlatAppearance.BorderSize = 0;
            btnSair.FlatStyle = FlatStyle.Flat;
            btnSair.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSair.ForeColor = Color.Black;
            btnSair.Location = new Point(120, 507);
            btnSair.Name = "btnSair";
            btnSair.Size = new Size(160, 50);
            btnSair.TabIndex = 15;
            btnSair.Text = "Sair";
            btnSair.UseVisualStyleBackColor = false;
            btnSair.Click += btnSair_Click;
            // 
            // btnSalvar
            // 
            btnSalvar.BackColor = Color.FromArgb(255, 210, 0);
            btnSalvar.FlatAppearance.BorderSize = 0;
            btnSalvar.FlatStyle = FlatStyle.Flat;
            btnSalvar.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSalvar.ForeColor = Color.Black;
            btnSalvar.Location = new Point(120, 395);
            btnSalvar.Name = "btnSalvar";
            btnSalvar.Size = new Size(160, 50);
            btnSalvar.TabIndex = 14;
            btnSalvar.Text = "Salvar";
            btnSalvar.UseVisualStyleBackColor = false;
            btnSalvar.Click += btnSalvar_Click;
            // 
            // btnLimpar
            // 
            btnLimpar.BackColor = Color.FromArgb(255, 210, 0);
            btnLimpar.FlatAppearance.BorderSize = 0;
            btnLimpar.FlatStyle = FlatStyle.Flat;
            btnLimpar.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnLimpar.ForeColor = Color.Black;
            btnLimpar.Location = new Point(120, 451);
            btnLimpar.Name = "btnLimpar";
            btnLimpar.Size = new Size(160, 50);
            btnLimpar.TabIndex = 16;
            btnLimpar.Text = "Limpar";
            btnLimpar.UseVisualStyleBackColor = false;
            btnLimpar.Click += btnLimpar_Click;
            // 
            // AbrirFormPIM
            // 
            AbrirFormPIM.ActiveLinkColor = Color.White;
            AbrirFormPIM.AutoSize = true;
            AbrirFormPIM.DisabledLinkColor = Color.White;
            AbrirFormPIM.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            AbrirFormPIM.LinkColor = Color.White;
            AbrirFormPIM.Location = new Point(74, 340);
            AbrirFormPIM.Name = "AbrirFormPIM";
            AbrirFormPIM.Size = new Size(252, 25);
            AbrirFormPIM.TabIndex = 17;
            AbrirFormPIM.TabStop = true;
            AbrirFormPIM.Text = "Sem nota do Pim? Clica aqui!";
            AbrirFormPIM.VisitedLinkColor = Color.White;
            AbrirFormPIM.LinkClicked += AbrirFormPIM_LinkClicked;
            // 
            // frmInserirNota
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(0, 39, 118);
            ClientSize = new Size(400, 581);
            Controls.Add(AbrirFormPIM);
            Controls.Add(btnLimpar);
            Controls.Add(btnSair);
            Controls.Add(btnSalvar);
            Controls.Add(txtPIM);
            Controls.Add(label5);
            Controls.Add(txtNP2);
            Controls.Add(label4);
            Controls.Add(txtNP1);
            Controls.Add(label3);
            Controls.Add(txtNomeCurso);
            Controls.Add(label2);
            Controls.Add(label1);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            Icon = (Icon)resources.GetObject("$this.Icon");
            MaximizeBox = false;
            Name = "frmInserirNota";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "UNIPSCORE";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtNP1;
        private Label label3;
        private TextBox txtNomeCurso;
        private Label label2;
        private Label label1;
        private TextBox txtNP2;
        private Label label4;
        private TextBox txtPIM;
        private Label label5;
        private Button btnSair;
        private Button btnSalvar;
        private Button btnLimpar;
        private LinkLabel AbrirFormPIM;
    }
}