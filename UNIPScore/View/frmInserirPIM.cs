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
    public partial class frmInserirPIM : Form
    {
        JsonConfig jsonConfig = new JsonConfig();
        ConexaoNota conexaoNota = new ConexaoNota();
        public frmInserirPIM()
        {
            InitializeComponent();
            CarregarPim();
        }

        private void CarregarPim()
        {
            txtPIM.Text = conexaoNota.RetonarNotaPIM(jsonConfig.Carregar().RA).ToString();
        }

        private void txtPIM_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsControl(e.KeyChar))
                return;

            if (!char.IsDigit(e.KeyChar) && e.KeyChar != '.' && e.KeyChar != ',')
            {
                e.Handled = true;
                return;
            }

            TextBox textBox = sender as TextBox;

            if ((e.KeyChar == ',' || e.KeyChar == '.') && (textBox.Text.Contains(",") || textBox.Text.Contains(".")))
            {
                e.Handled = true;
                return;
            }
        }

        private void btnSalvar_Click(object sender, EventArgs e)
        {
            VerificarCamposNotas();
        }

        private void btnSair_Click(object sender, EventArgs e)
        {
            AbrirForms();
        }

        private void ExibirMensagensErro(string erro)
        {
            MessageBox.Show(erro, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private void VerificarCamposNotas()
        {
            try
            {
                if (decimal.TryParse(txtPIM.Text, out decimal PIM))
                {
                    if (PIM < 0 || PIM > 10)
                    {
                        ExibirMensagensErro("A nota do PIM deve estar entre 0 e 10.");
                        return;
                    }
                    else
                        InserirNota(PIM);
                }
                else
                {
                    ExibirMensagensErro("A nota do PIM deve ser um número válido.");
                    return;
                }
            }
            catch (Exception ex)
            {
                ExibirMensagensErro("Ocorreu um erro ao verificar as notas: " + ex.Message);
            }
        }

        private void InserirNota(decimal PIM)
        {
            try
            {
                UsuarioLogado usuarioLogado = jsonConfig.Carregar();
                if (conexaoNota.AtualizarNotaPIM(usuarioLogado.RA, PIM))
                    AbrirForms();
                else
                    ExibirMensagensErro("Erro ao inserir as notas no banco de dados.");
            }
            catch (Exception ex)
            {
                ExibirMensagensErro("Ocorreu um erro ao inserir as notas: " + ex.Message);
            }
        }

        private void AbrirForms()
        {
            frmInserirNota frmInserirNota = new frmInserirNota();
            frmInserirNota.Show();
            this.Close();
        }


    }
}
