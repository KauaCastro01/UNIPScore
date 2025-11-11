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
    public partial class frmMenuPrincipal : Form
    {
        #region Métodos
        private void VerificarNotaECor()
        {
            CarregarNotaMediaDoUsuario();
            if (decimal.TryParse(lblNota.Text, out decimal nota))
            {
                if (nota >= 7)
                    lblNota.ForeColor = Color.Green;
                else if (nota > 5 && nota < 7)
                    lblNota.ForeColor = Color.Yellow;
                else
                    lblNota.ForeColor = Color.Red;
            }
        }
        #endregion


        public frmMenuPrincipal()
        {
            InitializeComponent();
            VerificarNotaECor();
            MostrarRA();
        }

        private void btnSair_Click(object sender, EventArgs e)
        {
            Environment.Exit(0);
        }

        private void btnInserir_Click(object sender, EventArgs e)
        {
            frmInserirNota frmInserirNota = new frmInserirNota();
            frmInserirNota.Show();
            this.Close();
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            frmEditar frmEditar = new frmEditar();
            frmEditar.Show();
            this.Close();
        }

        private void btnStatus_Click(object sender, EventArgs e)
        {
            frmStatus frmStatus = new frmStatus();
            frmStatus.ShowDialog();
        }

        private void btnConfig_Click(object sender, EventArgs e)
        {
            frmConfig frmConfig = new frmConfig();
            frmConfig.Show();
            this.Close();
        }

        private void CarregarNotaMediaDoUsuario()
        {
            decimal mediaFinal = 0;
            ConexaoNota conexaoNota = new ConexaoNota();
            List<MediaAluno> medias = conexaoNota.CalcularMedia();
            foreach (var nota in medias)
            {
                mediaFinal += nota.Media;
            }
            if (medias.Count > 0)
            {
                mediaFinal = mediaFinal / medias.Count;
                lblNota.Text = mediaFinal.ToString("F2");
            }
            else
                lblNota.Text = "0";
        }

        private void MostrarRA()
        {
            JsonConfig jsonConfig = new JsonConfig();
            UsuarioLogado user = jsonConfig.Carregar();
            lblRADoAluno.Text = user.RA;
        }

        private void btnRelatorio_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Em desenvolvimento...", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnNotaNecessaria_Click(object sender, EventArgs e)
        {
            frmNotaNecessaria frmNotaNecessaria = new frmNotaNecessaria();
            frmNotaNecessaria.ShowDialog();
        }
    }
}
