using Cafeteria.DAL;
using Cafeteria.ML.Pedido;
using System;
using System.Collections.Generic;

namespace Cafeteria.BLL
{
    public class PedidoBLL
    {
        public static List<Pedido> ListarPedidos()
        {
            try
            {
                var pedidos = PedidoDAL.GetPedidos();

                foreach (var pedido in pedidos)
                {
                    pedido.Itens = PedidoDAL.GetItensPorPedido(pedido.Id);

                    foreach (var item in pedido.Itens)
                    {
                        try
                        {
                            item.ProdutoNome = ProdutoBLL.GetProdutoById(item.ProdutoId).Nome;
                        }
                        catch
                        {
                            item.ProdutoNome = "Produto não encontrado";
                        }
                    }
                }

                return pedidos;
            }
            catch (Exception ex)
            {
                throw new Exception("Erro ao buscar pedidos na camada de negócios.", ex);
            }
        }

        public static void CriarPedido(Pedido pedido)
        {
            try
            {

                decimal total = 0;


                foreach(var item in pedido.Itens)
                {
                    total += item.Subtotal;
                }

                pedido.Total = total;

                PedidoDAL.CreatePedido(pedido);
            }
            catch (Exception ex)
            {
                throw new Exception("Erro ao criar pedido na camada de negócios.", ex);
            }
        }

        public static void AtualizarPedido(Pedido pedido)
        {
            try
            {
                PedidoDAL.UpdatePedido(pedido);
            }
            catch (Exception ex)
            {
                throw new Exception("Erro ao atualizar pedido na camada de negócios.", ex);
            }
        }

        public static void DeletarPedido(int pedidoId)
        {
            if (pedidoId <= 0)
                throw new ArgumentException("O ID do pedido deve ser maior que zero.");

            try
            {
                PedidoDAL.DeletePedido(pedidoId);
            }
            catch (Exception ex)
            {
                throw new Exception("Erro ao deletar pedido na camada de negócios.", ex);
            }
        }
    }
}
