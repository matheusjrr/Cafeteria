using Cafeteria.ML.Produto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cafeteria.ML.Pedido
{
    public class Pedido //espelho de dados

    {

        public int Id { get; set; }

        public string Cliente { get; set; }

        public DateTime DataPedido { get; set; }

        public StatusPedidoEnum Status { get; set; }

        public decimal Total { get; set; }

        public List<PedidoItem> Itens { get; set; } = new List<PedidoItem>();
        public Pedido(int id, string cliente, DateTime dataPedido, int status, decimal total)
        {

            Id = id;
            Cliente = cliente;
            DataPedido = dataPedido;
            Status = (StatusPedidoEnum)status;
            Total = total;

        }
    }
}
