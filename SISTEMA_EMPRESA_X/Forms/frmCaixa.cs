using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Text;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using SISTEMA_EMPRESA_X.DAO;

namespace SISTEMA_EMPRESA_X.Forms
{
    public partial class frmCaixa : Form
    {
        public frmCaixa()
        {
            InitializeComponent();
            CarregarCaixa();
        }

        private void CarregarCaixa()
        {
            CaixaDAO caixaDAO = new CaixaDAO();

            dgvCaixa.DataSource = caixaDAO.ListarVendasFinalizadas();

            decimal totalCaixa = caixaDAO.CalcularTotalCaixa();

            lblValorTotal.Text = "R$ " + totalCaixa.ToString("N2");
        }

        private void dgvCaixa_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
        private void lblRegistrodeVendas_Click(object sender, EventArgs e)
        {

        }

        private void btnAtualizar_Click(object sender, EventArgs e)
        {
            CarregarCaixa();
        }

        private void frmCaixa_Load(object sender, EventArgs e)
        {

        }
    }
}