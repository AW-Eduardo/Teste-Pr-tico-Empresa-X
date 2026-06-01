using Npgsql;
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
    public partial class FrmClientes : Form
    {
        private int idClienteSelecionado = 0;

        public FrmClientes()
        {
            InitializeComponent();
            CarregarClientes();
        }
        private void CarregarClientes()
        {
            ClienteDAO clienteDAO = new ClienteDAO();
            dgvClientes.DataSource = clienteDAO.Listar();
        }
        private void dgvClientes_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow linha = dgvClientes.Rows[e.RowIndex];

                idClienteSelecionado = Convert.ToInt32(linha.Cells["id_cliente"].Value);

                txtNome.Text = Convert.ToString(linha.Cells["nome"].Value);
                txtCPFCNPJ.Text = Convert.ToString(linha.Cells["cpf_cnpj"].Value);
                txtTelefone.Text = Convert.ToString(linha.Cells["telefone"].Value);
                txtEmail.Text = Convert.ToString(linha.Cells["email"].Value);

                chkPessoaFisica.Checked = Convert.ToBoolean(linha.Cells["pessoa_fisica"].Value);

                txtCEP.Text = Convert.ToString(linha.Cells["cep"].Value);
                txtLogradouro.Text = Convert.ToString(linha.Cells["logradouro"].Value);
                txtNumero.Text = Convert.ToString(linha.Cells["numero"].Value);
                txtComplemento.Text = Convert.ToString(linha.Cells["complemento"].Value);
                txtBairro.Text = Convert.ToString(linha.Cells["bairro"].Value);
                txtEstado.Text = Convert.ToString(linha.Cells["estado"].Value);
                txtCidade.Text = Convert.ToString(linha.Cells["cidade"].Value);
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void LblEmail_Click(object sender, EventArgs e)
        {

        }

        private void txtNome_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void label1_Click_1(object sender, EventArgs e)
        {

        }

        private void lblLimpar_Click(object sender, EventArgs e)
        {

        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            if (idClienteSelecionado == 0)
            {
                MessageBox.Show("Selecione um cliente na tabela para editar.");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtNome.Text))
            {
                MessageBox.Show("Informe o nome do cliente.");
                txtNome.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtCPFCNPJ.Text))
            {
                MessageBox.Show("Informe o CPF/CNPJ do cliente.");
                txtCPFCNPJ.Focus();
                return;
            }

            Cliente cliente = new Cliente();

            cliente.Id = idClienteSelecionado;
            cliente.Nome = txtNome.Text;
            cliente.CpfCnpj = txtCPFCNPJ.Text;
            cliente.Telefone = txtTelefone.Text;
            cliente.Email = txtEmail.Text;
            cliente.PessoaFisica = chkPessoaFisica.Checked;

            Endereco endereco = new Endereco();

            endereco.Cep = txtCEP.Text;
            endereco.Logradouro = txtLogradouro.Text;
            endereco.Numero = txtNumero.Text;
            endereco.Complemento = txtComplemento.Text;
            endereco.Bairro = txtBairro.Text;
            endereco.Cidade = txtCidade.Text;
            endereco.Estado = txtEstado.Text;

            cliente.Endereco = endereco;

            ClienteDAO clienteDAO = new ClienteDAO();
            clienteDAO.Editar(cliente);

            MessageBox.Show("Cliente editado com sucesso!");

            CarregarClientes();
        }

        private void lblExcluir_Click(object sender, EventArgs e)
        {

        }

        private void btnLimpar_Click(object sender, EventArgs e)
        {
            txtNome.Clear();
            txtCPFCNPJ.Clear();
            txtTelefone.Clear();
            txtEmail.Clear();
            txtPesquisarCliente.Clear();

            txtCEP.Clear();
            txtLogradouro.Clear();
            txtNumero.Clear();
            txtComplemento.Clear();
            txtBairro.Clear();
            txtCidade.Clear();
            txtEstado.Clear();

            chkPessoaFisica.Checked = false;
            idClienteSelecionado = 0;
            CarregarClientes();

            txtNome.Focus();
        }

        private void btnCadastrar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNome.Text))
            {
                MessageBox.Show("Informe o nome do cliente.");
                txtNome.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtCPFCNPJ.Text))
            {
                MessageBox.Show("Informe o CPF/CNPJ do cliente.");
                txtCPFCNPJ.Focus();
                return;
            }

            Cliente cliente = new Cliente();

            cliente.Nome = txtNome.Text;
            cliente.CpfCnpj = txtCPFCNPJ.Text;
            cliente.Telefone = txtTelefone.Text;
            cliente.Email = txtEmail.Text;
            cliente.PessoaFisica = chkPessoaFisica.Checked;

            Endereco endereco = new Endereco();

            endereco.Cep = txtCEP.Text;
            endereco.Logradouro = txtLogradouro.Text;
            endereco.Numero = txtNumero.Text;
            endereco.Complemento = txtComplemento.Text;
            endereco.Bairro = txtBairro.Text;
            endereco.Cidade = txtCidade.Text;
            endereco.Estado = txtEstado.Text;

            cliente.Endereco = endereco;

            ClienteDAO clienteDAO = new ClienteDAO();
            clienteDAO.Cadastrar(cliente);

            MessageBox.Show("Cliente cadastrado com sucesso!");
            CarregarClientes();

            txtNome.Clear();
            txtCPFCNPJ.Clear();
            txtTelefone.Clear();
            txtEmail.Clear();
            txtPesquisarCliente.Clear();

            txtCEP.Clear();
            txtLogradouro.Clear();
            txtNumero.Clear();
            txtComplemento.Clear();
            txtBairro.Clear();
            txtCidade.Clear();
            txtEstado.Clear();

            chkPessoaFisica.Checked = false;

            txtNome.Focus();
        }

        private void label1_Click_2(object sender, EventArgs e)
        {

        }

        private void btnPesquisar_Click_1(object sender, EventArgs e)
        {
            ClienteDAO clienteDAO = new ClienteDAO();

            if (string.IsNullOrWhiteSpace(txtPesquisarCliente.Text))
            {
                dgvClientes.DataSource = clienteDAO.Listar();
            }
            else
            {
                dgvClientes.DataSource = clienteDAO.Pesquisar(txtPesquisarCliente.Text);

            }
        }

        private void LblNomeCPFCNPJ_Click(object sender, EventArgs e)
        {
        }

        private void btnExcluir_Click(object sender, EventArgs e)
        {
            if (idClienteSelecionado == 0)
            {
                MessageBox.Show("Selecione um cliente na tabela para excluir.");
                return;
            }

            DialogResult resultado = MessageBox.Show(
                "Deseja realmente excluir este cliente?",
                "Confirmar exclusão",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning
            );

            if (resultado == DialogResult.Yes)
            {
                ClienteDAO clienteDAO = new ClienteDAO();
                clienteDAO.Excluir(idClienteSelecionado);

                MessageBox.Show("Cliente excluído com sucesso!");

                CarregarClientes();

                txtNome.Clear();
                txtCPFCNPJ.Clear();
                txtTelefone.Clear();
                txtEmail.Clear();
                txtPesquisarCliente.Clear();

                txtCEP.Clear();
                txtLogradouro.Clear();
                txtNumero.Clear();
                txtComplemento.Clear();
                txtBairro.Clear();
                txtCidade.Clear();
                txtEstado.Clear();

                chkPessoaFisica.Checked = false;

                idClienteSelecionado = 0;

                txtNome.Focus();
            }
        }
    }
}


