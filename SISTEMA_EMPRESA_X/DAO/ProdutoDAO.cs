using Npgsql;
using SISTEMA_EMPRESA_X.Classes;
using System;
using System.Data;

namespace SISTEMA_EMPRESA_X.DAO
{
    public class ProdutoDAO
    {
        public void Cadastrar(Produto produto)
        {
            using (NpgsqlConnection conexao = ConexaoBanco.ObterConexao())
            {
                conexao.Open();

                string sql = @"INSERT INTO produtos 
                               (produto, descricao, preco, estoque)
                               VALUES 
                               (@produto, @descricao, @preco, @estoque)";

                using (NpgsqlCommand cmd = new NpgsqlCommand(sql, conexao))
                {
                    cmd.Parameters.AddWithValue("@produto", produto.Nome);
                    cmd.Parameters.AddWithValue("@descricao", produto.Descricao);
                    cmd.Parameters.AddWithValue("@preco", produto.Preco);
                    cmd.Parameters.AddWithValue("@estoque", produto.Estoque);

                    cmd.ExecuteNonQuery();
                }
            }
        }
        public DataTable Listar()
        {
            using (NpgsqlConnection conexao = ConexaoBanco.ObterConexao())
            {
                conexao.Open();

                string sql = @"SELECT * FROM produtos;";

                using (NpgsqlDataAdapter da = new NpgsqlDataAdapter(sql, conexao))
                {
                    DataTable tabela = new DataTable();
                    da.Fill(tabela);

                    return tabela;
                }
            }
        }
        public DataTable Pesquisar(string termo)
        {
            using (NpgsqlConnection conexao = ConexaoBanco.ObterConexao())
            {
                conexao.Open();

                string sql = @"SELECT * FROM produtos
                       WHERE produto ILIKE @termo
                       OR descricao ILIKE @termo;";

                using (NpgsqlDataAdapter da = new NpgsqlDataAdapter(sql, conexao))
                {
                    da.SelectCommand.Parameters.AddWithValue("@termo", "%" + termo + "%");

                    DataTable tabela = new DataTable();
                    da.Fill(tabela);

                    return tabela;
                }
            }
        }
        public void Editar(Produto produto)
        {
            using (NpgsqlConnection conexao = ConexaoBanco.ObterConexao())
            {
                conexao.Open();

                string sql = @"UPDATE produtos
                       SET produto = @produto,
                           descricao = @descricao,
                           preco = @preco,
                           estoque = @estoque
                       WHERE id = @id";

                using (NpgsqlCommand cmd = new NpgsqlCommand(sql, conexao))
                {
                    cmd.Parameters.AddWithValue("@produto", produto.Nome);
                    cmd.Parameters.AddWithValue("@descricao", produto.Descricao);
                    cmd.Parameters.AddWithValue("@preco", produto.Preco);
                    cmd.Parameters.AddWithValue("@estoque", produto.Estoque);
                    cmd.Parameters.AddWithValue("@id", produto.Id);

                    cmd.ExecuteNonQuery();
                }
            }
        }
        public void Excluir(int idProduto)
        {
            using (NpgsqlConnection conexao = ConexaoBanco.ObterConexao())
            {
                conexao.Open();

                string sql = @"DELETE FROM produtos
                       WHERE id = @id";

                using (NpgsqlCommand cmd = new NpgsqlCommand(sql, conexao))
                {
                    cmd.Parameters.AddWithValue("@id", idProduto);
                    cmd.ExecuteNonQuery();
                }
            }

        }

    }
}