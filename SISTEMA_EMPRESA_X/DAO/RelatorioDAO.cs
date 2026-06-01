using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Npgsql;
using SISTEMA_EMPRESA_X.Classes;
using System.Data;
using System.Security.Cryptography.X509Certificates;

namespace SISTEMA_EMPRESA_X.DAO
{
    public class RelatorioDAO
    {
        public DataTable ListarClientes()
        {
            using (NpgsqlConnection conexao = ConexaoBanco.ObterConexao())
            {
                conexao.Open();

                string sql = @"SELECT * FROM VWCLIENTES;";

                using (NpgsqlDataAdapter da = new NpgsqlDataAdapter(sql, conexao))
                {
                    DataTable tabela = new DataTable();
                    da.Fill(tabela);

                    return tabela;
                }
            }
        }
        public DataTable ListarProdutosEstoque()
        {
            using (NpgsqlConnection conexao = ConexaoBanco.ObterConexao())
            {
                conexao.Open();

                string sql = @"SELECT * FROM VWPRODUTOS;";

                using (NpgsqlDataAdapter da = new NpgsqlDataAdapter(sql, conexao))
                {
                    DataTable tabela = new DataTable();
                    da.Fill(tabela);

                    return tabela;
                }
            }
        }
        public DataTable ListarVendas()
        {
            using (NpgsqlConnection conexao = ConexaoBanco.ObterConexao())
            {
                conexao.Open();

                string sql = @"SELECT * FROM VWVENDASFINALIZADAS;";

                using (NpgsqlDataAdapter da = new NpgsqlDataAdapter(sql, conexao))
                {
                    DataTable tabela = new DataTable();
                    da.Fill(tabela);

                    return tabela;
                }
            }
        }
    }
}
