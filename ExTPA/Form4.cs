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
    public partial class frmex1faca : Form
    {
        public frmex1faca()
        {
            InitializeComponent();
        }

        private void btncalcular_Click(object sender, EventArgs e)
        {
            int num, i;
            string resultado = "";

            num = Convert.ToInt32(txtnum.Text);
            i = 1;

            do
            {
                resultado = resultado + num + " x " + i + " = " + (num * i) + "\r\n";
                i++;
            }
            while (i <= 10);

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
