using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Trabalho_Crud_Album_da_Copa
{
    public partial class FrmMovimentacao : Form
    {
        public FrmMovimentacao(int ModoTela)
        {
            InitializeComponent();

            if(ModoTela == 0)
            {
                LBLMovimentacao.Text = "Venda";
            }
            else
            {
                LBLMovimentacao.Text = "Orçamento";
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void FrmMovimentacao_Load(object sender, EventArgs e)
        {

        }
    }
}
