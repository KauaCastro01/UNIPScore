using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.DirectoryServices.ActiveDirectory;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using UNIPScore.Conexao;

namespace UNIPScore.View
{
    public partial class frmEditar : Form
    {
        public frmEditar()
        {
            InitializeComponent();
            PopularDGV();
        }

        private void btnSalvar_Click(object sender, EventArgs e)
        {
            SelecionarMateria();
        }

        private void PopularDGV()
        {
            ConexaoNota conexaoNota = new ConexaoNota();
            conexaoNota.RetonarTodasAsNotas(dgv1);
        }

        private void btnSair_Click(object sender, EventArgs e)
        {
            frmMenuPrincipal frmMenuPrincipal = new frmMenuPrincipal();
            frmMenuPrincipal.Show();
            this.Close();
        }

        private void ExibirMensagemErro(string erro)
        {
            MessageBox.Show(erro, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private void SelecionarMateria()
        {
            if (dgv1.SelectedRows.Count > 0)
            {
                DataGridViewRow selectedRow = dgv1.SelectedRows[0];

                string Curso = selectedRow.Cells["NomeCurso"].Value?.ToString() ?? "";
                string NP1Texto = selectedRow.Cells["NP1"].Value?.ToString() ?? "0";
                string NP2Texto = selectedRow.Cells["NP2"].Value?.ToString() ?? "0";

                if (decimal.TryParse(NP1Texto, out decimal NP1) && decimal.TryParse(NP2Texto, out decimal NP2))
                    AbrirFormParaAtualizar(Curso, NP1, NP2);
                else
                    MessageBox.Show("Erro ao converter as notas. Verifique os dados.");
            }
            else
                ExibirMensagemErro("Selecione uma matéria para editar.");
        }

        private void AbrirFormParaAtualizar(string Curso, decimal NP1, decimal NP2)
        {
            frmInserirNota frmInserirNota = new frmInserirNota(Curso, NP1, NP2);
            frmInserirNota.Show();
            this.Close();
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            if (dgv1.SelectedRows.Count >= 1)
            {
                string curso = dgv1.SelectedRows[0].Cells["NomeCurso"].Value.ToString();
                decimal NP1 = Convert.ToDecimal(dgv1.SelectedRows[0].Cells["NP1"].Value);
                decimal NP2 = Convert.ToDecimal(dgv1.SelectedRows[0].Cells["NP2"].Value);
                AbrirFormParaAtualizar(curso, NP1, NP2);
            }
        }

        private void btnExcluir_Click(object sender, EventArgs e)
        {
            ExcluirNota();
        }

        private void ExcluirNota()
        {
            if (dgv1.SelectedRows.Count >= 1)
            {
                string resposta = MessageBox.Show("Tem certeza que deseja excluir essa nota?", "Confirmação", MessageBoxButtons.YesNo, MessageBoxIcon.Question).ToString();
                if (resposta == "Yes")
                {
                    string curso = dgv1.SelectedRows[0].Cells["NomeCurso"].Value.ToString();
                    decimal NP1 = Convert.ToDecimal(dgv1.SelectedRows[0].Cells["NP1"].Value);
                    decimal NP2 = Convert.ToDecimal(dgv1.SelectedRows[0].Cells["NP2"].Value);
                    ConexaoNota conexaoNota = new ConexaoNota();
                    conexaoNota.ExcluirNota(curso, NP1, NP2);
                    PopularDGV();
                }
            }
        }


    }
}
