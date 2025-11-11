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

namespace UNIPScore.View
{
    public partial class frmCadastro : Form
    {
        ConexaoUsuario conexaoUsuario = new ConexaoUsuario();
        HashSenha HashSenha = new HashSenha(System.Security.Cryptography.SHA256.Create());

        #region Botões
        public frmCadastro()
        {
            InitializeComponent();
        }

        private void btnEntrar_Click(object sender, EventArgs e)
        {
            VerificarCampos();
        }

        private void btnSair_Click(object sender, EventArgs e)
        {
            Form1 form1 = new Form1();
            form1.Show();
            this.Close();
        }

        private void cBoxMostrarSenha_CheckedChanged(object sender, EventArgs e)
        {
            txtSenha.UseSystemPasswordChar = !cBoxMostrarSenha.Checked;
            txtSenhaNovamente.UseSystemPasswordChar = !cBoxMostrarSenha.Checked;
        }
        #endregion

        #region Métodos
        private void MensagemErro(string erro)
        {
            MessageBox.Show(erro, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        private void VerificarCampos()
        {
            if (string.IsNullOrEmpty(txtNome.Text) || txtNome.Text.Length < 8)
                MensagemErro("O campo 'Nome' deve ter no minimo 8 caracteres");
            else if (string.IsNullOrEmpty(txtRA.Text) || txtRA.Text.Length < 7)
                MensagemErro("O campo 'RA' precisa de 7 caracteres");
            else if (string.IsNullOrEmpty(txtSenha.Text) || txtSenha.Text.Length < 6)
                MensagemErro("O campo 'Senha' deve ter no minimo 6 caracteres.");
            else if (txtSenha.Text != txtSenhaNovamente.Text)
                MensagemErro("As senhas não coincidem.");
            else
                CadastrarUsuario();
        }

        private void CadastrarUsuario()
        {
            try
            {
                if (conexaoUsuario.Cadastro(txtNome.Text, txtRA.Text, HashSenha.CriptografarSenha(txtSenha.Text)))
                    AbrirForms();
                else
                    MensagemErro("Erro ao cadastrar usuário. Verifique se o RA já não está cadastrado.");
            }
            catch(Exception erro)
            {
                MensagemErro("Erro ao conectar com o banco de dados. \n\n" + erro.Message);
            }
        }

        private void SalvarDadosUsuarioLogado()
        {
            UsuarioLogado usuarioLogado = new UsuarioLogado
            {
                RA = txtRA.Text,
                Senha = txtSenha.Text
            };
            JsonConfig salvarJson = new JsonConfig();
            salvarJson.Salvar(usuarioLogado.RA, usuarioLogado.Senha);
        }

        private void AbrirForms()
        {
            SalvarDadosUsuarioLogado();
            frmMenuPrincipal frmMenuPrincipal = new frmMenuPrincipal();
            frmMenuPrincipal.Show();
            this.Close();
        }

        #endregion
    }
}
