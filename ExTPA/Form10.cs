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
    public partial class frmex3faca : Form
    {
        public frmex3faca()
        {
            InitializeComponent();
        }

        private void btncalcular_Click(object sender, EventArgs e)
        {
            int qtdComodos, i = 1;
            double largura, comprimento, area, total = 0;
            string resultado = "";

            qtdComodos = Convert.ToInt32(txtcomodos.Text);

            do
            {
                largura = Convert.ToDouble(txtlarg.Text);
                comprimento = Convert.ToDouble(txtalt.Text);
                area = largura * comprimento;
                total += area;

                resultado += "Cômodo " + i + ": " + area + " m²\r\n";
                i++;
            }
            while (i <= qtdComodos);

            resultado += "Área total da residência: " + total + " m²";
            txtresultado.Text = resultado;
        }

        private void btnlimpar_Click(object sender, EventArgs e)
        {
            txtcomodos.Clear();
            txtalt.Clear();
            txtlarg.Clear();
            txtresultado.Clear();
            txtcomodos.Focus();
            
        }

        private void btnvoltar_Click(object sender, EventArgs e)
        {

        }
    }
}
