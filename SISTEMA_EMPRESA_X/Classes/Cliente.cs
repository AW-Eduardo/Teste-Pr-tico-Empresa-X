using System;
using SISTEMA_EMPRESA_X.Classes;
using SISTEMA_EMPRESA_X.DAO;

namespace SISTEMA_EMPRESA_X.Classes
{
    public class Cliente
    {
        public int Id { get; set; }
        public string Nome { get; set; }
        public bool PessoaFisica { get; set; }
        public string CpfCnpj { get; set; }
        public string Telefone { get; set; }
        public string Email { get; set; }
        public DateTime DataCadastro { get; set; }
        public Endereco Endereco { get; set; }
    }
}
