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
    public partial class FrmVendas : Form
    {
        private DataTable tabelaItens = new DataTable();
        private decimal valorTotal = 0;
        public FrmVendas()
        {
            InitializeComponent();
            CarregarClientes();
            CarregarProdutos();
            PrepararTabelaItens();
        }
        private void CarregarClientes()
        {
            ClienteDAO clienteDAO = new ClienteDAO();

            cmbCliente.DataSource = clienteDAO.Listar();
            cmbCliente.DisplayMember = "nome";
            cmbCliente.ValueMember = "id_cliente";
            cmbCliente.SelectedIndex = -1;
        }

        private void CarregarProdutos()
        {
            ProdutoDAO produtoDAO = new ProdutoDAO();

            cmbProduto.DataSource = produtoDAO.Listar();
            cmbProduto.DisplayMember = "produto";
            cmbProduto.ValueMember = "id";
            cmbProduto.SelectedIndex = -1;
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (cmbCliente.SelectedIndex == -1)
            {
                MessageBox.Show("Selecione um cliente para a venda.");
                return;
            }

            if (tabelaItens.Rows.Count == 0)
            {
                MessageBox.Show("Adicione pelo menos um item na venda.");
                return;
            }

            if (cmbFormaPagamento.SelectedIndex == -1)
            {
                MessageBox.Show("Selecione a forma de pagamento.");
                cmbFormaPagamento.Focus();
                return;
            }

            Venda venda = new Venda();

            venda.IdCliente = Convert.ToInt32(cmbCliente.SelectedValue);
            venda.DataConcluido = DateTime.Today;
            venda.Finalizado = true;
            venda.Observacao = txtObservacao.Text;
            venda.ValorTotal = valorTotal;

            List<VendaItem> itens = new List<VendaItem>();

            foreach (DataRow linha in tabelaItens.Rows)
            {
                VendaItem item = new VendaItem();

                item.IdProduto = Convert.ToInt32(linha["id_produto"]);
                item.Quantidade = Convert.ToInt32(linha["quantidade"]);
                item.ValorUnitario = Convert.ToDecimal(linha["valor_unitario"]);
                item.Subtotal = Convert.ToDecimal(linha["subtotal"]);

                itens.Add(item);
            }

            VendaDAO vendaDAO = new VendaDAO();
            vendaDAO.CadastrarVendaCompleta(venda, itens, cmbFormaPagamento.Text);

            MessageBox.Show("Venda finalizada com sucesso!");

            tabelaItens.Clear();
            AtualizarValorTotal();

            cmbCliente.SelectedIndex = -1;
            cmbProduto.SelectedIndex = -1;
            nudQuantidade.Value = 1;
            txtObservacao.Clear();
        }
        private void PrepararTabelaItens()
        {
            tabelaItens.Columns.Add("id_produto", typeof(int));
            tabelaItens.Columns.Add("produto", typeof(string));
            tabelaItens.Columns.Add("quantidade", typeof(int));
            tabelaItens.Columns.Add("valor_unitario", typeof(decimal));
            tabelaItens.Columns.Add("subtotal", typeof(decimal));

            dgvItensVenda.DataSource = tabelaItens;

            dgvItensVenda.Columns["id_produto"].Visible = false;
        }
    private void AtualizarValorTotal()
        {
            valorTotal = 0;

            foreach (DataRow linha in tabelaItens.Rows)
            {
                valorTotal += Convert.ToDecimal(linha["subtotal"]);
            }

            lblValorTotal.Text = "R$ " + valorTotal.ToString("N2");
        }

        private void btnAdicionarItem_Click(object sender, EventArgs e)
        {
            if (cmbProduto.SelectedIndex == -1)
            {
                MessageBox.Show("Selecione um produto.");
                return;
            }

            DataRowView produtoSelecionado = (DataRowView)cmbProduto.SelectedItem;

            int idProduto = Convert.ToInt32(produtoSelecionado["id"]);
            string nomeProduto = Convert.ToString(produtoSelecionado["produto"]);
            decimal valorUnitario = Convert.ToDecimal(produtoSelecionado["preco"]);
            int quantidade = Convert.ToInt32(nudQuantidade.Value);

            decimal subtotal = valorUnitario * quantidade;

            tabelaItens.Rows.Add(idProduto, nomeProduto, quantidade, valorUnitario, subtotal);

            AtualizarValorTotal();

            cmbProduto.SelectedIndex = -1;
            nudQuantidade.Value = 1;
        }

        private void btnRemoverItem_Click(object sender, EventArgs e)
        {
            if (dgvItensVenda.CurrentRow == null)
            {
                MessageBox.Show("Selecione um item para remover.");
                return;
            }

            int indiceLinha = dgvItensVenda.CurrentRow.Index;

            tabelaItens.Rows.RemoveAt(indiceLinha);

            AtualizarValorTotal();
        }

        private void lblAdicionarItem_Click(object sender, EventArgs e)
        {

        }

        private void lblItem_Click(object sender, EventArgs e)
        {

        }

        private void cmbFormaPagamento_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}