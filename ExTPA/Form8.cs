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
    public partial class frmex3enq : Form
    {
        public frmex3enq()
        {
            InitializeComponent();
        }

        private void btncalcular_Click(object sender, EventArgs e)
        {
            int qtdComodos, i = 1;
            double largura, comprimento, area, total = 0;
            string resultado = "";

            qtdComodos = Convert.ToInt32(txtcomodos.Text);

            while (i <= qtdComodos)
            {
                largura = Convert.ToDouble(txtlarg.Text);
                comprimento = Convert.ToDouble(txtlarg.Text);
                area = largura * comprimento;
                total += area;

                resultado += "Cômodo " + i + ": " + area + " m²\r\n";
                i++;
            }

            resultado += "Área total da residência: " + total + " m²";
            txtresultado.Text = resultado;
        }

        private void txtresultado_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtlarg_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnvoltar_Click(object sender, EventArgs e)
        {
            frmmenu menu = new frmmenu();
            this.Hide();
            menu.Show();
        }

        private void btnlimpar_Click(object sender, EventArgs e)
        {
            txtalt.Clear();
            txtresultado.Clear();
            txtlarg.Clear();
            txtalt.Focus();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }
    }
}
