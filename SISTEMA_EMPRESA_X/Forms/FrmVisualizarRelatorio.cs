using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Reporting.WinForms;
using System.IO;

namespace SISTEMA_EMPRESA_X.Forms
{
    public partial class FrmVisualizarRelatorio : Form
    {
        private ReportViewer reportViewer1;
        private DataTable dadosRelatorio;
        private string relatorioSelecionado;

        public FrmVisualizarRelatorio()
        {
            InitializeComponent();

            if (!DesignMode && LicenseManager.UsageMode != LicenseUsageMode.Designtime)
            {
                CriarReportViewer();
            }
        }
        public FrmVisualizarRelatorio(DataTable dados, string relatorio) : this()
        {
            dadosRelatorio = dados;
            relatorioSelecionado = relatorio;

            CarregarRelatorio();
        }
        private void CriarReportViewer()
        {
            reportViewer1 = new ReportViewer();

            reportViewer1.Dock = DockStyle.Fill;
            reportViewer1.ProcessingMode = ProcessingMode.Local;

            this.Controls.Add(reportViewer1);
        }
        private void CarregarRelatorio()
        {
            if (reportViewer1 == null)
            {
                return;
            }
            reportViewer1.LocalReport.DataSources.Clear();

            string caminhoRelatorio = "";
            string nomeDataSet = "";

            if (relatorioSelecionado == "VENDAS")
            {
                caminhoRelatorio = Path.Combine(Application.StartupPath, "Relatorios", "RelatorioVendas.rdlc");
                nomeDataSet = "dsVendas";
            }
            else if (relatorioSelecionado == "CLIENTES")
            {
                caminhoRelatorio = Path.Combine(Application.StartupPath, "Relatorios", "RelatorioClientes.rdlc");
                nomeDataSet = "dsClientes";
            }
            else if (relatorioSelecionado == "PRODUTOS")
            {
                caminhoRelatorio = Path.Combine(Application.StartupPath, "Relatorios", "RelatorioProdutos.rdlc");
                nomeDataSet = "dsProdutos";
            }
            if (!File.Exists(caminhoRelatorio))
            {
                MessageBox.Show("Arquivo do relatório não encontrado:\n" + caminhoRelatorio);
                return;
            }
            reportViewer1.LocalReport.ReportPath = caminhoRelatorio;

            ReportDataSource fonteDados = new ReportDataSource(nomeDataSet, dadosRelatorio);
            reportViewer1.LocalReport.DataSources.Add(fonteDados);

            reportViewer1.RefreshReport();
        }
        private void FrmVisualizarRelatorio_Load(object sender, EventArgs e)
        {
            if (reportViewer1 != null)
            {
                reportViewer1.RefreshReport();
            }
        }
    }
}