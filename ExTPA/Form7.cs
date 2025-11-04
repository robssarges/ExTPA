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
    public partial class frmex2faca : Form
    {
        public frmex2faca()
        {
            InitializeComponent();
        }

        private void btncalcular_Click(object sender, EventArgs e)
        {
            {
                double celsius = 10, fahrenheit;
                string resultado = "";

                do
                {
                    fahrenheit = (celsius * 1.8) + 32;
                    resultado = resultado + celsius + "°C = " + fahrenheit + "°F" + "\r\n";
                    celsius += 10;
                }
                while (celsius <= 100);

                txtresultado.Text = resultado;
            }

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
    }
}
