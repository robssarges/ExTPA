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
    public partial class frmmenu : Form
    {
        public frmmenu()
        {
            InitializeComponent();
        }

        private void ex1ParaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmex1para ex1para = new frmex1para();
            this.Hide();
            ex1para.Show();
        }

        private void ex1EnquantoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmex1enq ex1enq = new frmex1enq();
            this.Hide();
            ex1enq.Show();
        }

        private void ex1FaçaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmex1faca ex1faca = new frmex1faca();
            this.Hide();
            ex1faca.Show();
        }

        private void ex2EnquantoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmex2enq ex1enq = new frmex2enq();
            this.Hide();
            ex1enq.Show();
        }

        private void ex2ParaToolStripMenuItem_Click(object sender, EventArgs e)
        {
           frmex2para ex2para = new frmex2para();
            this.Hide();
            ex2para.Show();
        }

        private void ex2FaçaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmex2faca ex2faca = new frmex2faca();
            this.Hide();
            ex2faca.Show();
        }

        private void ex3EnquantoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmex3enq frmex3Enq = new frmex3enq();
            this.Hide();
            frmex3Enq.Show();
        }

        private void ex3ParaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmex3para ex3Para = new frmex3para();
            this.Hide();
            ex3Para.Show();
        }

        private void ex3FaçaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmex3faca ex3faca = new frmex3faca();
            this.Hide();
            ex3faca.Show();
        }
    }
    }

