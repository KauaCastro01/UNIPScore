using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using UNIPScore.Class;
using UNIPScore.Conexao;
using UNIPScore.Properties;

namespace UNIPScore.View
{
    public partial class frmAlterarSenha : Form
    {
        UsuarioLogado usuarioLogado;
        public frmAlterarSenha()
        {
            InitializeComponent();
        }

        private void btnAlterar_Click(object sender, EventArgs e)
        {
            VerificarCampos();
        }

        private void btnSair_Click(object sender, EventArgs e)
        {
            AbrirForms();
        }
        private void cBoxMostrarSenha_CheckedChanged(object sender, EventArgs e)
        {
            txtSenha.UseSystemPasswordChar = !cBoxMostrarSenha.Checked;
            txtSenhaNova.UseSystemPasswordChar = !cBoxMostrarSenha.Checked;
            txtSenhaNovamente.UseSystemPasswordChar = !cBoxMostrarSenha.Checked;
        }

        #region Métodos
        private void ExibirErroMensagem(string mensagem)
        {
            MessageBox.Show(mensagem, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private void VerificarCampos()
        {
            if (txtSenha.Text != Properties.Settings.Default.Senha)
                ExibirErroMensagem("A senha atual está incorreta!");
            else if (txtSenhaNova.Text == txtSenha.Text)
                ExibirErroMensagem("A nova senha não pode ser igual à atual!");
            else if (txtSenhaNova.Text.Length < 6)
                ExibirErroMensagem("A nova senha deve ter pelo menos 6 caracteres!");
            else if (txtSenhaNovamente.Text != txtSenhaNova.Text)
                ExibirErroMensagem("As senhas não coincidem!");
            else
                AlterarSenha();
        }

        private void AlterarSenha()
        {
            LembrarDeMim lembrarDeMim = new LembrarDeMim();
            ConexaoUsuario conexaoUsuario = new ConexaoUsuario();
            HashSenha HashSenha = new HashSenha(System.Security.Cryptography.SHA256.Create());
            if (conexaoUsuario.AlterarSenha(Properties.Settings.Default.RA, HashSenha.CriptografarSenha(txtSenhaNova.Text)))
            {
                MessageBox.Show("Senha alterada!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                lembrarDeMim.AtualizarSenha(txtSenhaNova.Text);
                AbrirForms();
            }
            else
            {
                ExibirErroMensagem("Erro para alterar senha!");
            }
        }

        private void AbrirForms()
        {
            frmConfig frmConfig = new frmConfig();
            frmConfig.Show();
            this.Close();
        }
        





        #endregion
    }
}
