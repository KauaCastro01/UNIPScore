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
    public partial class frmInserirNota : Form
    {
        ConexaoNota conexaoNota  = new ConexaoNota();
        JsonConfig JsonConfig = new JsonConfig();
        string nomeCursoAntigo = "";
        decimal NP1Antigo = 0;
        decimal NP2Antigo = 0;
        #region Botões
        public frmInserirNota(string nomeCursoAntigo = "", decimal NP1Antigo = 0, decimal NP2Antigo = 0)
        {
            InitializeComponent();
            CarregarPim();
            VerificararAtualizacao(nomeCursoAntigo, NP1Antigo, NP2Antigo);
            
        }

        private void btnSalvar_Click(object sender, EventArgs e)
        {
            VerificarCampo();
            VerificarCamposNotas();
        }

        private void btnLimpar_Click(object sender, EventArgs e)
        {
            LimparCampos();
        }
        private void btnSair_Click(object sender, EventArgs e)
        {
            frmMenuPrincipal frmMenuPrincipal = new frmMenuPrincipal();
            frmMenuPrincipal.Show();
            this.Close();
        }

        private void txtNP1_KeyPress(object sender, KeyPressEventArgs e)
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

        private void AbrirFormPIM_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frmInserirPIM frmInserirPIM = new frmInserirPIM();
            frmInserirPIM.Show();
            this.Close();
        }

        private void txtNP1_TextChanged(object sender, EventArgs e)
        {

        }
        #endregion

        #region Métodos
        private void LimparCampos()
        {
            txtNomeCurso.Clear();
            txtNP1.Clear();
            txtNP2.Clear();
            txtNomeCurso.Focus();
        }

        private void CarregarPim()
        {
            txtPIM.Text = conexaoNota.RetonarNotaPIM(JsonConfig.Carregar().RA).ToString();
        }
        private void ExibirMensagensErro(string erro)
        {
            MessageBox.Show(erro, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private void VerificarCamposNotas()
        {
            try
            {
                if (decimal.TryParse(txtNP1.Text, out decimal NP1))
                {
                    if (NP1 < 0 || NP1 > 10)
                    {
                        ExibirMensagensErro("A nota NP1 deve estar entre 0 e 10.");
                        return;
                    }
                }
                else
                {
                    ExibirMensagensErro("A nota NP1 deve ser um número válido.");
                    return;
                }
                    
                if (decimal.TryParse(txtNP2.Text, out decimal NP2))
                {
                    if (NP2 < 0 || NP2 > 10)
                    {
                        ExibirMensagensErro("A nota NP2 deve estar entre 0 e 10.");
                        return;
                    }
                }
                else
                {
                    ExibirMensagensErro("A nota NP2 deve ser um número válido.");
                    return;
                }
                if(string.IsNullOrEmpty(nomeCursoAntigo))
                    InserirNota(NP1, NP2);
                else
                    AtualizarNota(NP1, NP2);

            }
            catch (Exception ex)
            {
                ExibirMensagensErro("Ocorreu um erro ao verificar as notas: " + ex.Message);
            }
        }

        private void InserirNota(decimal NP1, decimal NP2)
        {
            try
            {
                UsuarioLogado usuarioLogado = JsonConfig.Carregar();
                decimal PIM = decimal.Parse(txtPIM.Text );
                if (conexaoNota.CadastrarNota(txtNomeCurso.Text, usuarioLogado.RA, NP1, NP2,PIM))
                    LimparCampos();
                else
                    ExibirMensagensErro("Erro ao inserir as notas.");
            }
            catch (Exception ex)
            {
                ExibirMensagensErro("Ocorreu um erro ao inserir as notas: " + ex.Message);
            }
        }

        private void AtualizarNota(decimal NP1, decimal NP2)
        {
            try
            {
                UsuarioLogado usuarioLogado = JsonConfig.Carregar();
                if (conexaoNota.AtualizarNota(nomeCursoAntigo, txtNomeCurso.Text, NP1Antigo, NP1, NP2Antigo, NP2, Convert.ToDecimal(txtPIM.Text)))
                    AbrirFormsEditar();
                else
                    ExibirMensagensErro("Erro ao inserir as notas no banco de dados.");
            }
            catch (Exception ex)
            {
                ExibirMensagensErro("Ocorreu um erro ao inserir as notas: " + ex.Message);
            }
        }

        private void AbrirFormsEditar()
        {
            frmEditar frmEditar = new frmEditar();
            frmEditar.Show();
            this.Close();
        }

        private void VerificarCampo()
        {
            if (string.IsNullOrWhiteSpace(txtNomeCurso.Text))
                ExibirMensagensErro("O campo Nome do Curso é obrigatório.");
        }

        private void PopularCampoParaAtualizar(string nomeCurso, decimal NP1, decimal NP2)
        {
            txtNomeCurso.Text = nomeCurso;
            txtNP1.Text = NP1.ToString();
            txtNP2.Text = NP2.ToString();
            nomeCursoAntigo = nomeCurso;
            NP1Antigo = NP1;
            NP2Antigo = NP2;
        }

        private void VerificararAtualizacao(string nomeCurso, decimal NP1, decimal NP2)
        {
            if (!string.IsNullOrWhiteSpace(nomeCurso))
                PopularCampoParaAtualizar(nomeCurso, NP1, NP2);
        }

        #endregion


    }
}
