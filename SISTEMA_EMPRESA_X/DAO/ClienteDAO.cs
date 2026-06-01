using Npgsql;
using SISTEMA_EMPRESA_X.Classes;
using System;
using System.Data;

namespace SISTEMA_EMPRESA_X.DAO
{
    public class ClienteDAO
    {
        public void Cadastrar(Cliente cliente)
        {
            using (NpgsqlConnection conexao = ConexaoBanco.ObterConexao())
            {
                conexao.Open();

                string sql = @"INSERT INTO clientes
                               (nome, pessoa_fisica, cpf_cnpj, telefone, email)
                               VALUES
                               (@nome, @pessoa_fisica, @cpf_cnpj, @telefone, @email)
                               RETURNING id";

                using (NpgsqlCommand cmd = new NpgsqlCommand(sql, conexao))
                {
                    cmd.Parameters.AddWithValue("@nome", cliente.Nome);
                    cmd.Parameters.AddWithValue("@pessoa_fisica", cliente.PessoaFisica);
                    cmd.Parameters.AddWithValue("@cpf_cnpj", cliente.CpfCnpj);
                    cmd.Parameters.AddWithValue("@telefone", cliente.Telefone);
                    cmd.Parameters.AddWithValue("@email", cliente.Email);

                    int idCliente = Convert.ToInt32(cmd.ExecuteScalar());
                    if (cliente.Endereco != null)

                    {
                        string sqlEndereco = @"INSERT INTO endereco
                           (cep, logradouro, numero, complemento, bairro, cidade, estado, id_cliente)
                           VALUES
                           (@cep, @logradouro, @numero, @complemento, @bairro, @cidade, @estado, @id_cliente)";

                        using (NpgsqlCommand cmdEndereco = new NpgsqlCommand(sqlEndereco, conexao))
                        {
                            cmdEndereco.Parameters.AddWithValue("@cep", cliente.Endereco.Cep);
                            cmdEndereco.Parameters.AddWithValue("@logradouro", cliente.Endereco.Logradouro);
                            cmdEndereco.Parameters.AddWithValue("@numero", cliente.Endereco.Numero);
                            cmdEndereco.Parameters.AddWithValue("@complemento", cliente.Endereco.Complemento);
                            cmdEndereco.Parameters.AddWithValue("@bairro", cliente.Endereco.Bairro);
                            cmdEndereco.Parameters.AddWithValue("@cidade", cliente.Endereco.Cidade);
                            cmdEndereco.Parameters.AddWithValue("@estado", cliente.Endereco.Estado);
                            cmdEndereco.Parameters.AddWithValue("@id_cliente", idCliente);

                            cmdEndereco.ExecuteNonQuery();
                        }
                    }
                }
            }
        }
        public DataTable Listar()
        {
            using (NpgsqlConnection conexao = ConexaoBanco.ObterConexao())
            {
                conexao.Open();

                string sql = @"SELECT * FROM vwclientes;";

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

                string sql = @"SELECT * FROM vwclientes
                       WHERE nome ILIKE @termo
                       OR cpf_cnpj ILIKE @termo
                       OR email ILIKE @termo
                       OR telefone ILIKE @termo;";

                using (NpgsqlDataAdapter da = new NpgsqlDataAdapter(sql, conexao))
                {
                    da.SelectCommand.Parameters.AddWithValue("@termo", "%" + termo + "%");

                    DataTable tabela = new DataTable();
                    da.Fill(tabela);

                    return tabela;
                }
            }
        }

        public void Editar(Cliente cliente)
        {
            using (NpgsqlConnection conexao = ConexaoBanco.ObterConexao())
            {
                conexao.Open();

                string sqlCliente = @"UPDATE clientes
                              SET nome = @nome,
                                  pessoa_fisica = @pessoa_fisica,
                                  cpf_cnpj = @cpf_cnpj,
                                  telefone = @telefone,
                                  email = @email
                              WHERE id = @id";

                using (NpgsqlCommand cmd = new NpgsqlCommand(sqlCliente, conexao))
                {
                    cmd.Parameters.AddWithValue("@nome", cliente.Nome);
                    cmd.Parameters.AddWithValue("@pessoa_fisica", cliente.PessoaFisica);
                    cmd.Parameters.AddWithValue("@cpf_cnpj", cliente.CpfCnpj);
                    cmd.Parameters.AddWithValue("@telefone", cliente.Telefone);
                    cmd.Parameters.AddWithValue("@email", cliente.Email);
                    cmd.Parameters.AddWithValue("@id", cliente.Id);

                    cmd.ExecuteNonQuery();
                }

                if (cliente.Endereco != null)
                {
                    string sqlEndereco = @"UPDATE endereco
                                   SET cep = @cep,
                                       logradouro = @logradouro,
                                       numero = @numero,
                                       complemento = @complemento,
                                       bairro = @bairro,
                                       cidade = @cidade,
                                       estado = @estado
                                   WHERE id_cliente = @id_cliente";

                    using (NpgsqlCommand cmdEndereco = new NpgsqlCommand(sqlEndereco, conexao))
                    {
                        cmdEndereco.Parameters.AddWithValue("@cep", cliente.Endereco.Cep);
                        cmdEndereco.Parameters.AddWithValue("@logradouro", cliente.Endereco.Logradouro);
                        cmdEndereco.Parameters.AddWithValue("@numero", cliente.Endereco.Numero);
                        cmdEndereco.Parameters.AddWithValue("@complemento", cliente.Endereco.Complemento);
                        cmdEndereco.Parameters.AddWithValue("@bairro", cliente.Endereco.Bairro);
                        cmdEndereco.Parameters.AddWithValue("@cidade", cliente.Endereco.Cidade);
                        cmdEndereco.Parameters.AddWithValue("@estado", cliente.Endereco.Estado);
                        cmdEndereco.Parameters.AddWithValue("@id_cliente", cliente.Id);

                        cmdEndereco.ExecuteNonQuery();
                    }
                }
            }
        }
        public void Excluir(int idCliente)
        {
            using (NpgsqlConnection conexao = ConexaoBanco.ObterConexao())
            {
                conexao.Open();

                string sqlEndereco = @"DELETE FROM endereco
                               WHERE id_cliente = @id_cliente";

                using (NpgsqlCommand cmdEndereco = new NpgsqlCommand(sqlEndereco, conexao))
                {
                    cmdEndereco.Parameters.AddWithValue("@id_cliente", idCliente);
                    cmdEndereco.ExecuteNonQuery();
                }

                string sqlCliente = @"DELETE FROM clientes
                              WHERE id = @id";

                using (NpgsqlCommand cmdCliente = new NpgsqlCommand(sqlCliente, conexao))
                {
                    cmdCliente.Parameters.AddWithValue("@id", idCliente);
                    cmdCliente.ExecuteNonQuery();
                }
            }
        }
    }
}