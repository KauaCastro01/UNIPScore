using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace UNIPScore.View
{
    public partial class frmAvaliacao : Form
    {
        public frmAvaliacao()
        {
            InitializeComponent();
        }

        private void txtNota_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsControl(e.KeyChar))
                return;
        }

        private void btnSalvar_Click(object sender, EventArgs e)
        {
            VerificarCampo();
        }

        private void btnSair_Click(object sender, EventArgs e)
        {
            AbrirFormsConfig();
        }

        #region Métodos
        
        private void ExibirErroMensagem(string mensagem)
        {
            MessageBox.Show(mensagem, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private void VerificarCampo()
        {
            try
            {
                if (int.TryParse(txtNota.Text, out int nota))
                {
                    if(nota < 0 || nota > 5)
                        ExibirErroMensagem("A nota deve estar entre 0 e 5.");
                    else
                    {
                        MessageBox.Show("Nota salva com sucesso!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        AbrirFormsConfig();
                    }
                }
                else
                    ExibirErroMensagem("A nota deve ser um número válido.");
            }
            catch(Exception erro)
            {
                ExibirErroMensagem(erro.ToString());
            }
        }

        private void AbrirFormsConfig()
        {
            frmConfig frmConfig = new frmConfig();
            frmConfig.Show();
            this.Close();
        }

        #endregion

    }
}
