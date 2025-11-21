using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Trabalho_POO
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void cADASTRARToolStripMenuItem_Click(object sender, EventArgs e)
        {
            cadastrar ca = new cadastrar();
            ca.Show();
        }

        private void cONSULTARToolStripMenuItem_Click(object sender, EventArgs e)
        {
            consultar cc = new consultar();
            cc.Show();
        }

        private void cAIXAToolStripMenuItem_Click(object sender, EventArgs e)
        {
            caixa fa = new caixa();
            fa.Show();

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }
    }
}
