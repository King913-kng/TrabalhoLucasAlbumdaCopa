using System;
using System.Windows.Forms;

namespace Trabalho_Crud_Album_da_Copa
{
    public partial class ALBUMDACOPA2026 : Form
    {
        public ALBUMDACOPA2026()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void toolStripTextBox1_Click(object sender, EventArgs e)
        {

        }

        private void cadastroToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmCadCliente frm = new frmCadCliente();
            frm.ShowDialog();
        }

        private void clienteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            
        }

        private void movimentacaoToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void vendaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrmMovimentacao frm = new FrmMovimentacao(0);
            frm.Show();
        }

        private void orcamentoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrmMovimentacao frm = new FrmMovimentacao(1);
            frm.Show();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }
    }
}
