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
    public partial class frmNotaNecessaria : Form
    {
        public frmNotaNecessaria()
        {
            InitializeComponent();
            CarregarNotas();
        }

        private void CarregarNotas()
        {
            ConexaoNota conexaoNota = new ConexaoNota();
            conexaoNota.PopularDgvNotaNecessaria(dataGridView1);
        }

    }
}
