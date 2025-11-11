using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.Intrinsics.Arm;
using System.Security.Cryptography;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using UNIPScore.Class;
using UNIPScore.Conexao;

namespace UNIPScore.View
{
    public partial class frmLogin : Form
    {
        public HashSenha GerarHash = new HashSenha(SHA256.Create());
        ConexaoUsuario conexaoUsuario = new ConexaoUsuario();

        LembrarDeMim LembrarDeMim = new LembrarDeMim();
        #region Botões
        public frmLogin()
        {
            InitializeComponent();
            if (Properties.Settings.Default.LembrarDeMim)
                PopularCampos();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            VerificarUsuario();
        }

        private void btnSair_Click(object sender, EventArgs e)
        {
            Form1 form1 = new Form1();
            form1.Show();
            this.Hide();
        }

        private void cBoxMostrarSenha_CheckedChanged(object sender, EventArgs e)
        {
            txtSenha.UseSystemPasswordChar = !cBoxMostrarSenha.Checked;
        }

        private void cBoxLembrarDeMim_CheckedChanged(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(txtRA.Text) && !string.IsNullOrEmpty(txtSenha.Text))
                EventosLembrarDeMim();
        }
        #endregion

        #region Métodos

        private void MensagemErro(string erro)
        {
            MessageBox.Show(erro, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private void VerificarUsuario()
        {
            try
            {
                if (conexaoUsuario.Login(txtRA.Text, GerarHash.CriptografarSenha(txtSenha.Text)))
                    AbrirForms();
                else
                    MensagemErro("RA ou Senha incorretos!");
            }
            catch(Exception erro)
            {
                MensagemErro("Erro ao conectar com o banco de dados. \n\n" + erro.Message);
            }
        }

        private void EventosLembrarDeMim()
        {
            if (cBoxLembrarDeMim.Checked)
                LembrarDeMim.Salvar(txtRA.Text, txtSenha.Text, true);
            else
                LembrarDeMim.Excluir();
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
        private void PopularCampos()
        {
            var (usuario, senha, lembrarDeMim) = LembrarDeMim.Carregar();
            txtRA.Text = usuario;
            txtSenha.Text = senha;
            cBoxLembrarDeMim.Checked = lembrarDeMim;
        }
        #endregion
    }
}
