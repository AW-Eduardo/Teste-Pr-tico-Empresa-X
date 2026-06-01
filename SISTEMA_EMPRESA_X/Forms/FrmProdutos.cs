using SISTEMA_EMPRESA_X.Classes;
using SISTEMA_EMPRESA_X.DAO;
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
    public partial class FrmProdutos : Form
    {
        private int idProdutoSelecionado = 0;
        public FrmProdutos()
        {
            InitializeComponent();
            CarregarProdutos();
        }
        private void CarregarProdutos()
        {
            ProdutoDAO produtoDAO = new ProdutoDAO();
            dgvProdutos.DataSource = produtoDAO.Listar();
        }
        private void lblPesquisarProduto_Click(object sender, EventArgs e)
        {

        }

        private void lblCadastroProduto_Click(object sender, EventArgs e)
        {

        }

        private void txtProduto_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnCadastrar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtProduto.Text))
            {
                MessageBox.Show("Informe o nome do produto.");
                txtProduto.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtPreco.Text))
            {
                MessageBox.Show("Informe o preço do produto.");
                txtPreco.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtEstoque.Text))
            {
                MessageBox.Show("Informe o estoque do produto.");
                txtEstoque.Focus();
                return;
            }

            Produto produto = new Produto();

            produto.Nome = txtProduto.Text;
            produto.Descricao = txtDescricao.Text;
            produto.Preco = Convert.ToDecimal(txtPreco.Text);
            produto.Estoque = Convert.ToInt32(txtEstoque.Text);

            ProdutoDAO produtoDAO = new ProdutoDAO();
            produtoDAO.Cadastrar(produto);

            MessageBox.Show("Produto cadastrado com sucesso!");

            CarregarProdutos();

            txtProduto.Clear();
            txtDescricao.Clear();
            txtPreco.Clear();
            txtEstoque.Clear();
            txtPesquisarProduto.Clear();

            idProdutoSelecionado = 0;

            txtProduto.Focus();
        }
        private void dgvProdutos_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow linha = dgvProdutos.Rows[e.RowIndex];

                idProdutoSelecionado = Convert.ToInt32(linha.Cells["id"].Value);

                txtProduto.Text = Convert.ToString(linha.Cells["produto"].Value);
                txtDescricao.Text = Convert.ToString(linha.Cells["descricao"].Value);
                txtPreco.Text = Convert.ToString(linha.Cells["preco"].Value);
                txtEstoque.Text = Convert.ToString(linha.Cells["estoque"].Value);
            }
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            if (idProdutoSelecionado == 0)
            {
                MessageBox.Show("Selecione um produto na tabela para editar.");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtProduto.Text))
            {
                MessageBox.Show("Informe o nome do produto.");
                txtProduto.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtPreco.Text))
            {
                MessageBox.Show("Informe o preço do produto.");
                txtPreco.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtEstoque.Text))
            {
                MessageBox.Show("Informe o estoque do produto.");
                txtEstoque.Focus();
                return;
            }

            Produto produto = new Produto();

            produto.Id = idProdutoSelecionado;
            produto.Nome = txtProduto.Text;
            produto.Descricao = txtDescricao.Text;
            produto.Preco = Convert.ToDecimal(txtPreco.Text);
            produto.Estoque = Convert.ToInt32(txtEstoque.Text);

            ProdutoDAO produtoDAO = new ProdutoDAO();
            produtoDAO.Editar(produto);

            MessageBox.Show("Produto editado com sucesso!");

            CarregarProdutos();

            idProdutoSelecionado = 0;

            txtProduto.Clear();
            txtDescricao.Clear();
            txtPreco.Clear();
            txtEstoque.Clear();
            txtPesquisarProduto.Clear();

            txtProduto.Focus();
        }

        private void btnExcluir_Click(object sender, EventArgs e)
        {
            if (idProdutoSelecionado == 0)
            {
                MessageBox.Show("Selecione um produto na tabela para excluir.");
                return;
            }

            DialogResult resultado = MessageBox.Show(
                "Deseja realmente excluir este produto?",
                "Confirmar exclusão",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning
            );

            if (resultado == DialogResult.Yes)
            {
                ProdutoDAO produtoDAO = new ProdutoDAO();
                produtoDAO.Excluir(idProdutoSelecionado);

                MessageBox.Show("Produto excluído com sucesso!");

                CarregarProdutos();

                txtProduto.Clear();
                txtDescricao.Clear();
                txtPreco.Clear();
                txtEstoque.Clear();
                txtPesquisarProduto.Clear();

                idProdutoSelecionado = 0;

                txtProduto.Focus();
            }
        }

        private void btnPesquisar_Click(object sender, EventArgs e)
        {
            ProdutoDAO produtoDAO = new ProdutoDAO();

            if (string.IsNullOrWhiteSpace(txtPesquisarProduto.Text))
            {
                dgvProdutos.DataSource = produtoDAO.Listar();
            }
            else
            {
                dgvProdutos.DataSource = produtoDAO.Pesquisar(txtPesquisarProduto.Text);
            }
        }

        private void btnLimpar_Click(object sender, EventArgs e)
        {
            txtProduto.Clear();
            txtDescricao.Clear();
            txtPreco.Clear();
            txtEstoque.Clear();
            txtPesquisarProduto.Clear();

            idProdutoSelecionado = 0;

            CarregarProdutos();

            txtProduto.Focus();
        }
    }
}
