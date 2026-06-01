using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using SISTEMA_EMPRESA_X.DAO;

namespace SISTEMA_EMPRESA_X.Forms
{
    public partial class frmRelatorios : Form
    {
        private string relatorioSelecionado = "";
        private DataTable dadosRelatorio = new DataTable();

        public frmRelatorios()
        {
            InitializeComponent();
        }
        private void CarregarRelatorioClientes()
        {
            RelatorioDAO relatorioDAO = new RelatorioDAO();

            dadosRelatorio = relatorioDAO.ListarClientes();
            dgvRelatorios.DataSource = dadosRelatorio;

            relatorioSelecionado = "CLIENTES";
        }
        private void CarregarRelatorioProdutos()
        {
            RelatorioDAO relatorioDAO = new RelatorioDAO();

            dadosRelatorio = relatorioDAO.ListarProdutosEstoque();
            dgvRelatorios.DataSource = dadosRelatorio;

            relatorioSelecionado = "PRODUTOS";
        }
        private void CarregarRelatorioVendas()
        {
            RelatorioDAO relatorioDAO = new RelatorioDAO();

            dadosRelatorio = relatorioDAO.ListarVendas();
            dgvRelatorios.DataSource = dadosRelatorio;

            relatorioSelecionado = "VENDAS";
        }
        private void btnRelatorioClientes_Click(object sender, EventArgs e)
        {
            CarregarRelatorioClientes();
        }
        private void btnProdutos_Click(object sender, EventArgs e)
        {
            CarregarRelatorioProdutos();
        }
        private void btnRelatorioVendas_Click(object sender, EventArgs e)
        {
            CarregarRelatorioVendas();
        }
        private void btnGerarRelatorio_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(relatorioSelecionado))
            {
                MessageBox.Show("Selecione um tipo de relatório primeiro.");
                return;
            }
            if (dadosRelatorio.Rows.Count == 0)
            {
                MessageBox.Show("Não há dados para gerar o relatório.");
                return;
            }
            FrmVisualizarRelatorio telaRelatorio = new FrmVisualizarRelatorio(dadosRelatorio, relatorioSelecionado);
            telaRelatorio.ShowDialog();
        }
    }
}