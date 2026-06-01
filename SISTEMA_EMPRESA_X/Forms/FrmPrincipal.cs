using SISTEMA_EMPRESA_X.Classes;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SISTEMA_EMPRESA_X.Forms
{
    public partial class FrmPrincipal : Form
    {
        public FrmPrincipal()
        {
            InitializeComponent();
        }

        private void FrmPrincipal_Load(object sender, EventArgs e)
        {

        }

        private void BtnTestarConexao_Click(object sender, EventArgs e)
        {
            try
            {
                using (var conexao = ConexaoBanco.ObterConexao())
                {
                    conexao.Open();
                    MessageBox.Show("Conexão realizada com sucesso!");
                }
            }
            catch (Exception erro)
            {
                MessageBox.Show("Erro ao conectar: " + erro.Message);
            }
        }
        private void treeView1_AfterSelect(object sender, TreeViewEventArgs e)
        {
        }
        private void panel1_Paint(object sender, PaintEventArgs e)
        {
        }
        private void BtnProduto_Click(object sender, EventArgs e)
        {
            FrmProdutos telaProdutos = new FrmProdutos();
            telaProdutos.ShowDialog();
        }
        private void timermenu_Tick(object sender, EventArgs e)
        {
            
        }
        private void BtnClientes_Click(object sender, EventArgs e)
        {
            FrmClientes telaClientes = new FrmClientes();
            telaClientes.ShowDialog();
        }
        private void BtnCaixa_Click(object sender, EventArgs e)
        {
            frmCaixa telaCaixa = new frmCaixa();
            telaCaixa.ShowDialog();
        }
        private void pictureBox1_Click(object sender, EventArgs e)
        {
        }
        private void BtnVendas_Click(object sender, EventArgs e)
        {
            FrmVendas telaVendas = new FrmVendas();
            telaVendas.ShowDialog();
        }
        private void BtnSair_Click(object sender, EventArgs e)
        {
        }
        private void LblSGX_Click(object sender, EventArgs e)
        {
        }
        private void panelCanto_Paint(object sender, PaintEventArgs e)
        {
        }
        private void BtnRelatorios_Click(object sender, EventArgs e)
        {
            frmRelatorios telaRelatorios = new frmRelatorios();
            telaRelatorios.ShowDialog();
        }

        private void LblSistemadeGestao_Click(object sender, EventArgs e)
        {

        }
    }
}