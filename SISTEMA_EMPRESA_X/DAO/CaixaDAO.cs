using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Npgsql;
using SISTEMA_EMPRESA_X.Classes;
using System.Data;

namespace SISTEMA_EMPRESA_X.DAO
{
    public class CaixaDAO
    {
        public DataTable ListarVendasFinalizadas()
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

        public decimal CalcularTotalCaixa()
        {
            using (NpgsqlConnection conexao = ConexaoBanco.ObterConexao())
            {
                conexao.Open();

                string sql = @"SELECT COALESCE(SUM(VALOR_TOTAL), 0) 
                               FROM VWVENDASFINALIZADAS;";

                using (NpgsqlCommand cmd = new NpgsqlCommand(sql, conexao))
                {
                    return Convert.ToDecimal(cmd.ExecuteScalar());
                }
            }
        }
    }
}
