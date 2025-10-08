using Cafeteria.ML.Genero;
using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.IO;

namespace Cafeteria.DAL
{
    public class GeneroDAL
    {
        private static string path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Cafeteria.db");

        private static SQLiteConnection DbConnection()
        {
            var connection = new SQLiteConnection("Data Source=" + path);
            connection.Open();
            return connection;
        }

        // Retorna todos os gêneros
        public static List<Genero> GetGeneros()
        {
            List<Genero> generos = new List<Genero>();

            try
            {
                using (var connection = DbConnection())
                using (var comando = new SQLiteCommand("SELECT * FROM Generos;", connection))
                using (var reader = comando.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        int id = Convert.ToInt32(reader["Id"]);
                        string nome = reader["Nome"].ToString();
                        string descricao = reader["Descricao"].ToString();

                        Genero genero = new Genero(id, nome, descricao);
                        generos.Add(genero);
                    }
                }

                return generos;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Erro ao buscar gêneros: " + ex.Message);
                throw;
            }
        }

        // Retorna um gênero pelo ID
        public static Genero GetGeneroById(int id)
        {
            try
            {
                using (var connection = DbConnection())
                using (var comando = new SQLiteCommand("SELECT * FROM Generos WHERE Id = @id;", connection))
                {
                    comando.Parameters.AddWithValue("@id", id);

                    using (var reader = comando.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            string nome = reader["Nome"].ToString();
                            string descricao = reader["Descricao"].ToString();
                            return new Genero(id, nome, descricao);
                        }
                    }
                }

                return null;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Erro ao buscar gênero por ID: " + ex.Message);
                throw;
            }
        }

        // Cria um novo gênero
        public static void CreateGenero(string nome, string descricao)
        {
            try
            {
                using (var connection = DbConnection())
                using (var comando = new SQLiteCommand("INSERT INTO Generos (Nome, Descricao) VALUES (@nome, @descricao);", connection))
                {
                    comando.Parameters.AddWithValue("@nome", nome);
                    comando.Parameters.AddWithValue("@descricao", descricao);
                    comando.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Erro ao criar gênero: " + ex.Message);
                throw;
            }
        }

        // Atualiza um gênero
        public static void UpdateGenero(int id, string nome, string descricao)
        {
            try
            {
                using (var connection = DbConnection())
                using (var comando = new SQLiteCommand("UPDATE Generos SET Nome = @nome, Descricao = @descricao WHERE Id = @id;", connection))
                {
                    comando.Parameters.AddWithValue("@id", id);
                    comando.Parameters.AddWithValue("@nome", nome);
                    comando.Parameters.AddWithValue("@descricao", descricao);
                    comando.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Erro ao atualizar gênero: " + ex.Message);
                throw;
            }
        }

        // Exclui um gênero
        public static void DeleteGenero(int id)
        {
            try
            {
                using (var connection = DbConnection())
                using (var comando = new SQLiteCommand("DELETE FROM Generos WHERE Id = @id;", connection))
                {
                    comando.Parameters.AddWithValue("@id", id);
                    comando.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Erro ao deletar gênero: " + ex.Message);
                throw;
            }
        }
    }
}
