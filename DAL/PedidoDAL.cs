using Cafeteria.ML.Pedido;
using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.IO;

namespace Cafeteria.DAL
{
    public class PedidoDAL
    {
        private static string path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Cafeteria.db");

        private static SQLiteConnection DbConnection()
        {
            var connection = new SQLiteConnection("Data Source=" + path);
            connection.Open();
            return connection;
        }

        // Retorna todos os pedidos
        public static List<Pedido> GetPedidos()
        {
            List<Pedido> pedidos = new List<Pedido>();

            try
            {
                using (var connection = DbConnection())
                using (var comando = new SQLiteCommand("SELECT * FROM Pedidos;", connection))
                using (var reader = comando.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        int id = Convert.ToInt32(reader["Id"]);
                        string cliente = reader["Cliente"].ToString();
                        DateTime dataPedido = Convert.ToDateTime(reader["DataPedido"]);
                        int statusInt = Convert.ToInt32(reader["Status"]);
                        StatusPedidoEnum status = Enum.IsDefined(typeof(StatusPedidoEnum), statusInt)
                                                    ? (StatusPedidoEnum)statusInt
                                                    : StatusPedidoEnum.Pendente;
                        decimal total = Convert.ToDecimal(reader["Total"]);

                        Pedido pedido = new Pedido(id, cliente, dataPedido, (int)status, total);
                        pedidos.Add(pedido);
                    }
                }

                return pedidos;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Erro ao buscar pedidos: " + ex.Message);
                throw;
            }
        }

        // Retorna os itens de um pedido
        public static List<PedidoItem> GetItensPorPedido(int pedidoId)
        {
            List<PedidoItem> itens = new List<PedidoItem>();

            try
            {
                using (var connection = DbConnection())
                using (var comando = new SQLiteCommand("SELECT * FROM PedidoItens WHERE PedidoId = @pedidoId;", connection))
                {
                    comando.Parameters.AddWithValue("@pedidoId", pedidoId);

                    using (var reader = comando.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            int id = Convert.ToInt32(reader["Id"]);
                            int produtoId = Convert.ToInt32(reader["ProdutoId"]);
                            int quantidade = Convert.ToInt32(reader["Quantidade"]);
                            decimal precoUnitario = Convert.ToDecimal(reader["PrecoUnitario"]);

                            PedidoItem item = new PedidoItem(id, pedidoId, produtoId, quantidade, precoUnitario);
                            itens.Add(item);
                        }
                    }
                }

                return itens;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Erro ao buscar itens do pedido: " + ex.Message);
                throw;
            }
        }

        // Cria um novo pedido com itens
        public static void CreatePedido(Pedido pedido)
        {
            try
            {
                using (var connection = DbConnection())
                using (var transaction = connection.BeginTransaction())
                {
                    // Inserir pedido e obter ID
                    using (var comando = new SQLiteCommand(@"
                        INSERT INTO Pedidos (Cliente, DataPedido, Status, Total) 
                        VALUES (@cliente, @dataPedido, @status, @total);
                        SELECT last_insert_rowid();
                    ", connection))
                    {
                        comando.Parameters.AddWithValue("@cliente", pedido.Cliente);
                        comando.Parameters.AddWithValue("@dataPedido", pedido.DataPedido);
                        comando.Parameters.AddWithValue("@status", (int)pedido.Status);
                        comando.Parameters.AddWithValue("@total", pedido.Total);

                        pedido.Id = Convert.ToInt32(comando.ExecuteScalar());
                    }

                    // Inserir itens do pedido
                    foreach (var item in pedido.Itens)
                    {
                        using (var comandoItem = new SQLiteCommand(@"
                            INSERT INTO PedidoItens (PedidoId, ProdutoId, Quantidade, PrecoUnitario)
                            VALUES (@pedidoId, @produtoId, @quantidade, @precoUnitario);
                        ", connection))
                        {
                            comandoItem.Parameters.AddWithValue("@pedidoId", pedido.Id);
                            comandoItem.Parameters.AddWithValue("@produtoId", item.ProdutoId);
                            comandoItem.Parameters.AddWithValue("@quantidade", item.Quantidade);
                            comandoItem.Parameters.AddWithValue("@precoUnitario", item.PrecoUnitario);

                            comandoItem.ExecuteNonQuery();
                        }
                    }

                    transaction.Commit();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Erro ao criar pedido: " + ex.Message);
                throw;
            }
        }

        // Atualiza um pedido e seus itens
        public static void UpdatePedido(Pedido pedido)
        {
            try
            {
                using (var connection = DbConnection())
                using (var transaction = connection.BeginTransaction())
                {
                    // Atualizar pedido
                    using (var comando = new SQLiteCommand(@"
                        UPDATE Pedidos
                        SET Cliente = @cliente,
                            DataPedido = @dataPedido,
                            Status = @status,
                            Total = @total
                        WHERE Id = @id;
                    ", connection))
                    {
                        comando.Parameters.AddWithValue("@id", pedido.Id);
                        comando.Parameters.AddWithValue("@cliente", pedido.Cliente);
                        comando.Parameters.AddWithValue("@dataPedido", pedido.DataPedido);
                        comando.Parameters.AddWithValue("@status", (int)pedido.Status);
                        comando.Parameters.AddWithValue("@total", pedido.Total);
                        comando.ExecuteNonQuery();
                    }

                    // Excluir itens antigos
                    using (var comandoExcluir = new SQLiteCommand("DELETE FROM PedidoItens WHERE PedidoId = @pedidoId;", connection))
                    {
                        comandoExcluir.Parameters.AddWithValue("@pedidoId", pedido.Id);
                        comandoExcluir.ExecuteNonQuery();
                    }

                    // Inserir novos itens
                    foreach (var item in pedido.Itens)
                    {
                        using (var comandoItem = new SQLiteCommand(@"
                            INSERT INTO PedidoItens (PedidoId, ProdutoId, Quantidade, PrecoUnitario)
                            VALUES (@pedidoId, @produtoId, @quantidade, @precoUnitario);
                        ", connection))
                        {
                            comandoItem.Parameters.AddWithValue("@pedidoId", pedido.Id);
                            comandoItem.Parameters.AddWithValue("@produtoId", item.ProdutoId);
                            comandoItem.Parameters.AddWithValue("@quantidade", item.Quantidade);
                            comandoItem.Parameters.AddWithValue("@precoUnitario", item.PrecoUnitario);
                            comandoItem.ExecuteNonQuery();
                        }
                    }

                    transaction.Commit();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Erro ao atualizar pedido: " + ex.Message);
                throw;
            }
        }

        // Exclui um pedido e seus itens
        public static void DeletePedido(int pedidoId)
        {
            try
            {
                using (var connection = DbConnection())
                using (var transaction = connection.BeginTransaction())
                {
                    // Excluir itens
                    using (var comandoItens = new SQLiteCommand("DELETE FROM PedidoItens WHERE PedidoId = @pedidoId;", connection))
                    {
                        comandoItens.Parameters.AddWithValue("@pedidoId", pedidoId);
                        comandoItens.ExecuteNonQuery();
                    }

                    // Excluir pedido
                    using (var comandoPedido = new SQLiteCommand("DELETE FROM Pedidos WHERE Id = @id;", connection))
                    {
                        comandoPedido.Parameters.AddWithValue("@id", pedidoId);
                        comandoPedido.ExecuteNonQuery();
                    }

                    transaction.Commit();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Erro ao deletar pedido: " + ex.Message);
                throw;
            }
        }
    }
}
