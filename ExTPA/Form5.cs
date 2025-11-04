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
    public partial class frmex2enq : Form
    {
        public frmex2enq()
        {
            InitializeComponent();
        }

        private void lblnum_Click(object sender, EventArgs e)
        {

        }

        private void btncalcular_Click(object sender, EventArgs e)
        {
            
                double celsius = 10, fahrenheit;
                string resultado = "";

                while (celsius <= 100)
                {
                fahrenheit = (celsius * 1.8) + 32;
                    resultado = resultado + celsius + "°C = " + fahrenheit + "°F" + "\r\n";
                    celsius += 10;
                }

                txtresultado.Text = resultado;
            


        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void btnlimpar_Click(object sender, EventArgs e)
        {
            
            txtresultado.Clear();
            txtresultado.Focus();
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

        private void lnltab_Click(object sender, EventArgs e)
        {

        }
    }
}
