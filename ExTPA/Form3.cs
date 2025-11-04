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
    public partial class frmex1enq : Form
    {
        public frmex1enq()
        {
            InitializeComponent();
        }

        private void btncalcular_Click(object sender, EventArgs e)
        {
            
                int num, i;
                string resultado = "";

                num = Convert.ToInt32(txtnum.Text);
                i = 1;

                while (i <= 10)
                {
                    resultado = resultado + num + " x " + i + " = " + (num * i) + "\r\n";
                    i++;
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

        private void txtresultado_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtnum_TextChanged(object sender, EventArgs e)
        {

        }

        private void lnltab_Click(object sender, EventArgs e)
        {

        }

        private void lblnum_Click(object sender, EventArgs e)
        {

        }
    }
}
