using Npgsql;
using SISTEMA_EMPRESA_X.Classes;
using System;
using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;

namespace SISTEMA_EMPRESA_X.DAO
{
    public class VendaDAO
    {
        public int CadastrarVenda(Venda venda)
        {
            using (var conexao = ConexaoBanco.ObterConexao())
            {
                conexao.Open();

                string sql = @"INSERT INTO VENDAS
                    (ID_CLIENTE, DATA_CONCLUIDO, FINALIZADO, OBSERVACAO, VALOR_TOTAL)
                    VALUES
                    (@ID_CLIENTE, @DATA_CONCLUIDO, @FINALIZADO, @OBSERVACAO, @VALOR_TOTAL)

                    RETURNING CODIGO_PEDIDO;
                ";

                using (var comando = new NpgsqlCommand(sql, conexao))
                {
                    comando.Parameters.AddWithValue("@ID_CLIENTE", venda.IdCliente);
                    comando.Parameters.AddWithValue("@DATA_CONCLUIDO", venda.DataConcluido);
                    comando.Parameters.AddWithValue("@FINALIZADO", venda.Finalizado);
                    comando.Parameters.AddWithValue("@OBSERVACAO", venda.Observacao);
                    comando.Parameters.AddWithValue("@VALOR_TOTAL", venda.ValorTotal);

                    return Convert.ToInt32(comando.ExecuteScalar());
                }
            }
        }

        public void CadastrarItemVenda(VendaItem item)
        {
            using (var conexao = ConexaoBanco.ObterConexao())
            {
                conexao.Open();

                string sql = @"
                    INSERT INTO VENDAS_ITENS
                    (CODIGO_PEDIDO, ID_PRODUTO, QUANTIDADE, VALOR_UNITARIO, SUBTOTAL)
                    VALUES
                    (@CODIGO_PEDIDO, @ID_PRODUTO, @QUANTIDADE, @VALOR_UNITARIO, @SUBTOTAL);
                ";

                using (var comando = new NpgsqlCommand(sql, conexao))
                {
                    comando.Parameters.AddWithValue("@CODIGO_PEDIDO", item.CodigoPedido);
                    comando.Parameters.AddWithValue("@ID_PRODUTO", item.IdProduto);
                    comando.Parameters.AddWithValue("@QUANTIDADE", item.Quantidade);
                    comando.Parameters.AddWithValue("@VALOR_UNITARIO", item.ValorUnitario);
                    comando.Parameters.AddWithValue("@SUBTOTAL", item.Subtotal);

                    comando.ExecuteNonQuery();
                }
            }
        }
        public void CadastrarVendaCompleta(Venda venda, List<VendaItem> itens, string formaPagamento)
        {
            int codigoPedido = CadastrarVenda(venda);

            foreach (VendaItem item in itens)
            {
                item.CodigoPedido = codigoPedido;
                CadastrarItemVenda(item);
            }

            RegistrarEntradaCaixa(codigoPedido, venda.ValorTotal, formaPagamento);
        }

        private void RegistrarEntradaCaixa(int codigoPedido, decimal valor, string formaPagamento)
        {
            using (var conexao = ConexaoBanco.ObterConexao())
            {
                conexao.Open();

                string sql = @"
            INSERT INTO CAIXA
            (CODIGO_PEDIDO, ENTRADA, SAIDA, VALOR, FORMA_PAGAMENTO)
            VALUES
            (@CODIGO_PEDIDO, TRUE, FALSE, @VALOR, @FORMA_PAGAMENTO);
        ";

                using (var comando = new NpgsqlCommand(sql, conexao))
                {
                    comando.Parameters.AddWithValue("@CODIGO_PEDIDO", codigoPedido);
                    comando.Parameters.AddWithValue("@VALOR", valor);
                    comando.Parameters.AddWithValue("@FORMA_PAGAMENTO", formaPagamento);

                    comando.ExecuteNonQuery();
                }
            }
        }
    }
}