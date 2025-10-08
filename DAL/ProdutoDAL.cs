using Cafeteria.ML.Produto;
using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.IO;

namespace Cafeteria.DAL
{
    public class ProdutoDAL
    {
        // Caminho do banco de dados SQLite
        private static string path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Cafeteria.db");

        // Método para abrir conexão com o banco
        private static SQLiteConnection DbConnection()
        {
            var connection = new SQLiteConnection("Data Source=" + path);
            connection.Open();
            return connection;
        }

        // Retorna todos os produtos cadastrados
        public static List<Produto> GetProdutos()
        {
            List<Produto> produtos = new List<Produto>();

            try
            {
                using (var connection = DbConnection())
                using (var comando = new SQLiteCommand("SELECT * FROM Produtos;", connection))
                using (var reader = comando.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        int id = Convert.ToInt32(reader["Id"]);
                        string nome = reader["Nome"].ToString();
                        decimal preco = Convert.ToDecimal(reader["Preco"]);
                        TipoProdutoEnum tipo = (TipoProdutoEnum)Convert.ToInt32(reader["Tipo"]);
                        string descricao = reader["Descricao"].ToString();
                        int generoId = Convert.ToInt32(reader["GeneroId"]);
                        bool temGluten = Convert.ToInt32(reader["TemGluten"]) == 1;
                        string tipoBebida = reader["TipoBebida"].ToString();
                        string imagemPath = reader["ImagemPath"].ToString();
                        DateTime dataCadastro = Convert.ToDateTime(reader["DataCadastro"]);

                        Produto produto = new Produto(id, nome, preco, tipo, descricao, generoId, temGluten, tipoBebida, imagemPath, dataCadastro);
                        produtos.Add(produto);
                    }
                }

                return produtos;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Erro ao buscar produtos: " + ex.Message);
                throw;
            }
        }

        // Retorna um produto específico pelo ID
        public static Produto GetProdutoById(int id)
        {
            try
            {
                using (var connection = DbConnection())
                using (var comando = new SQLiteCommand("SELECT * FROM Produtos WHERE Id = @id;", connection))
                {
                    comando.Parameters.AddWithValue("@id", id);

                    using (var reader = comando.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            int Id = Convert.ToInt32(reader["Id"]);
                            string Nome = reader["Nome"].ToString();
                            decimal Preco = Convert.ToDecimal(reader["Preco"]);
                            TipoProdutoEnum Tipo = (TipoProdutoEnum)Convert.ToInt32(reader["Tipo"]);
                            string Descricao = reader["Descricao"].ToString();
                            int GeneroId = Convert.ToInt32(reader["GeneroId"]);
                            bool TemGluten = Convert.ToInt32(reader["TemGluten"]) == 1;
                            string TipoBebida = reader["TipoBebida"].ToString();
                            string ImagemPath = reader["ImagemPath"].ToString();
                            DateTime DataCadastro = Convert.ToDateTime(reader["DataCadastro"]);

                            return new Produto(Id, Nome, Preco, Tipo, Descricao, GeneroId, TemGluten, TipoBebida, ImagemPath, DataCadastro);
                        }
                    }
                }

                return null;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Erro ao buscar produto por ID: " + ex.Message);
                throw;
            }
        }

        // Cria um novo produto
        public static void CreateProduto(string nome, decimal preco, int tipo, string descricao, int generoId, bool temGluten, string tipoBebida, string imagemPath, DateTime dataCadastro)
        {
            try
            {
                using (var connection = DbConnection())
                using (var comando = new SQLiteCommand(@"
                    INSERT INTO Produtos (Nome, Preco, Tipo, Descricao, GeneroId, TemGluten, TipoBebida, ImagemPath, DataCadastro)
                    VALUES (@nome, @preco, @tipo, @descricao, @generoId, @temGluten, @tipoBebida, @imagemPath, @dataCadastro);
                ", connection))
                {
                    comando.Parameters.AddWithValue("@nome", nome);
                    comando.Parameters.AddWithValue("@preco", preco);
                    comando.Parameters.AddWithValue("@tipo", tipo);
                    comando.Parameters.AddWithValue("@descricao", descricao);
                    comando.Parameters.AddWithValue("@generoId", generoId);
                    comando.Parameters.AddWithValue("@temGluten", temGluten ? 1 : 0);
                    comando.Parameters.AddWithValue("@tipoBebida", tipoBebida);
                    comando.Parameters.AddWithValue("@imagemPath", imagemPath);
                    comando.Parameters.AddWithValue("@dataCadastro", dataCadastro);

                    comando.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Erro ao criar produto: " + ex.Message);
                throw;
            }
        }

        // Atualiza um produto existente
        public static void UpdateProduto(int id, string nome, decimal preco, int tipo, string descricao, int generoId, bool temGluten, string tipoBebida, string imagemPath, DateTime dataCadastro)
        {
            try
            {
                using (var connection = DbConnection())
                using (var comando = new SQLiteCommand(@"
                    UPDATE Produtos
                    SET Nome = @nome,
                        Preco = @preco,
                        Tipo = @tipo,
                        Descricao = @descricao,
                        GeneroId = @generoId,
                        TemGluten = @temGluten,
                        TipoBebida = @tipoBebida,
                        ImagemPath = @imagemPath,
                        DataCadastro = @dataCadastro
                    WHERE Id = @id;
                ", connection))
                {
                    comando.Parameters.AddWithValue("@id", id);
                    comando.Parameters.AddWithValue("@nome", nome);
                    comando.Parameters.AddWithValue("@preco", preco);
                    comando.Parameters.AddWithValue("@tipo", tipo);
                    comando.Parameters.AddWithValue("@descricao", descricao);
                    comando.Parameters.AddWithValue("@generoId", generoId);
                    comando.Parameters.AddWithValue("@temGluten", temGluten ? 1 : 0);
                    comando.Parameters.AddWithValue("@tipoBebida", tipoBebida);
                    comando.Parameters.AddWithValue("@imagemPath", imagemPath);
                    comando.Parameters.AddWithValue("@dataCadastro", dataCadastro);

                    comando.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Erro ao atualizar produto: " + ex.Message);
                throw;
            }
        }

        // Exclui um produto pelo ID
        public static void DeleteProduto(int id)
        {
            try
            {
                using (var connection = DbConnection())
                using (var comando = new SQLiteCommand("DELETE FROM Produtos WHERE Id = @id;", connection))
                {
                    comando.Parameters.AddWithValue("@id", id);
                    comando.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Erro ao deletar produto: " + ex.Message);
                throw;
            }
        }
    }
}
