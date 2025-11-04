using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ExTPA
{
    public partial class frmex1para : Form
    {
        public frmex1para()
        {
            InitializeComponent();
        }

        private void btncalcular_Click(object sender, EventArgs e)
        {
            
            int num, i;
            string resultado = "";

            num = Convert.ToInt32(txtnum.Text);

            for (i = 1; i <= 10; i++)
            {
                resultado = resultado + num + " x " + i + " = " + (num * i) + "\r\n";
            }

            txtresultado.Text = resultado;
        }

        private void btnlimpar_Click(object sender, EventArgs e)
        {
            txtnum.Clear();
            txtresultado.Clear();
            txtnum.Focus();
        }

        private void btnvoltar_Click(object sender, EventArgs e)
        {
            frmmenu menu = new frmmenu();
            this.Hide();
            menu.Show();
        }
    }
}
