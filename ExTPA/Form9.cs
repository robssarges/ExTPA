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
    public partial class frmex3para : Form
    {
        public frmex3para()
        {
            InitializeComponent();
        }

        private void btncalcular_Click(object sender, EventArgs e)
        {
            double largura, comprimento, area;
            int i;

            largura = Convert.ToDouble(txtlarg.Text);
            comprimento = Convert.ToDouble(txtalt.Text);
            area = 0;

            for (i = 1; i <= 1; i++)
            {
                area = largura * comprimento;
            }

            txtresultado.Text = "A área da casa é: " + area.ToString("F2") + " m²";
        }

        private void btnlimpar_Click(object sender, EventArgs e)
        {
            txtalt.Clear();
            txtresultado.Clear();
            txtlarg.Clear();
            txtalt.Focus();
        }

        private void btnvoltar_Click(object sender, EventArgs e)
        {
            frmmenu menu = new frmmenu();
            this.Hide();
            menu.Show();
        }

        private void btncalcular_Click_1(object sender, EventArgs e)
        {
            int qtdComodos, i;
            double largura, comprimento, area, total = 0;
            string resultado = "";

            qtdComodos = Convert.ToInt32(txtcomodos.Text);

            for (i = 1; i <= qtdComodos; i++)
            {
                largura = Convert.ToDouble(txtlarg.Text);
                comprimento = Convert.ToDouble(txtalt.Text);
                area = largura * comprimento;
                total += area;

                resultado += "Cômodo " + i + ": " + area + " m²\r\n";
            }

            resultado += "Área total da residência: " + total + " m²";
            txtresultado.Text = resultado;
        }

        private void btnlimpar_Click_1(object sender, EventArgs e)
        {
            txtalt.Clear();
            txtresultado.Clear();
            txtlarg.Clear();
            txtalt.Focus();
        }

        private void btnvoltar_Click_1(object sender, EventArgs e)
        {
            frmmenu menu = new frmmenu();
            this.Hide();
            menu.Show();
        }
    }
}
