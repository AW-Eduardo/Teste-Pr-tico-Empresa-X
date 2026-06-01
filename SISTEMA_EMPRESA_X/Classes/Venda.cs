using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SISTEMA_EMPRESA_X.Classes
{
    public class Venda
    {
        public int CodigoPedido { get; set; }
        public int IdCliente { get; set; }
        public DateTime DataPedido { get; set; }
        public DateTime? DataConcluido { get; set; }
        public bool Cancelado { get; set; }
        public DateTime? DataCancelado { get; set; }
        public bool Finalizado { get; set; }
        public string Observacao { get; set; }
        public decimal ValorTotal { get; set; }
        public Cliente Cliente { get; set; }
        public List<VendaItem> Itens { get; set; }
    }
}
