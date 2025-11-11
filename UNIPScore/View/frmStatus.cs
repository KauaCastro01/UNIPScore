using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using UNIPScore.Conexao;

namespace UNIPScore.View
{
    public partial class frmStatus : Form
    {
        public frmStatus()
        {
            InitializeComponent();
            CarregarNotas();
        }

        private void btnSair_Click(object sender, EventArgs e)
        {
            frmMenuPrincipal frmMenuPrincipal = new frmMenuPrincipal();
            frmMenuPrincipal.Show();
            this.Close();
        }

        private void CarregarNotas()
        {
            ConexaoNota conexaoNota = new ConexaoNota();
            conexaoNota.PopularDgvStatus(dataGridView1);
        }
    }
}
