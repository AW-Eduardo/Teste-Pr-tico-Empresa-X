using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SISTEMA_EMPRESA_X.Classes
{
    public class Caixa
    {
        public int Id { get; set; }
        public int CodigoPedido { get; set; }
        public bool Entrada { get; set; }
        public bool Saida { get; set; }
        public decimal Valor { get; set; }
        public string FormaPagamento { get; set; }

        public Venda Venda { get; set; }
    }
}
