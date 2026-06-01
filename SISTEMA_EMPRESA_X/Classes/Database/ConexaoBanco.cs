using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Npgsql;

namespace SISTEMA_EMPRESA_X.Classes
{
    public class ConexaoBanco
    {
        private static string stringConexao =
    "Host=localhost;Port=5432;Database=EMPRESA_X;Username=sistema;Password=acesso123";

        public static NpgsqlConnection ObterConexao()
        {
            return new NpgsqlConnection(stringConexao);
        }
    }
}
