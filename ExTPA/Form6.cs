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
    public partial class frmex2para : Form
    {
        public frmex2para()
        {
            InitializeComponent();
        }

        private void Form6_Load(object sender, EventArgs e)
        {



        }

        private void btncalcular_Click(object sender, EventArgs e)
        {
            {
                double celsius, fahrenheit;
                string resultado = "";

                for (celsius = 10; celsius <= 100; celsius += 10)
                {
                    fahrenheit = (celsius * 1.8) + 32;
                    resultado = resultado + celsius + "°C = " + fahrenheit + "°F" + "\r\n";
                }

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

        private void txtresultado_TextChanged(object sender, EventArgs e)
        {

        }

        private void lblgraus_Click(object sender, EventArgs e)
        {

        }
    }
}
