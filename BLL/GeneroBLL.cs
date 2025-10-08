using Cafeteria.DAL;
using Cafeteria.ML.Genero;
using System;
using System.Collections.Generic;

namespace Cafeteria.BLL
{
    public class GeneroBLL
    {
        public static List<Genero> ListarGeneros()
        {
            try
            {
                return GeneroDAL.GetGeneros();
            }
            catch (Exception ex)
            {
                throw new Exception("Erro ao buscar os gêneros na camada de negócios.", ex);
            }
        }

        public static Genero GetGeneroById(int id)
        {
            if (id <= 0)
                throw new ArgumentException("O ID do gênero deve ser maior que zero.");

            try
            {
                var genero = GeneroDAL.GetGeneroById(id);

                if (genero == null)
                    throw new Exception("Gênero não encontrado.");

                return genero;
            }
            catch (Exception ex)
            {
                throw new Exception("Erro ao buscar gênero na camada de negócios.", ex);
            }
        }

        public static void CriarGenero(string nome, string descricao)
        {
            try
            {
                GeneroDAL.CreateGenero(nome, descricao);
            }
            catch (Exception ex)
            {
                throw new Exception("Erro ao criar gênero na camada de negócios.", ex);
            }
        }

        public static void AtualizarGenero(int id, string nome, string descricao)
        {
            try
            {
                GeneroDAL.UpdateGenero(id, nome, descricao);
            }
            catch (Exception ex)
            {
                throw new Exception("Erro ao atualizar gênero na camada de negócios.", ex);
            }
        }

        public static void DeletarGenero(int id)
        {
            if (id <= 0)
                throw new ArgumentException("O ID do gênero deve ser maior que zero.");

            try
            {
                GeneroDAL.DeleteGenero(id);
            }
            catch (Exception ex)
            {
                throw new Exception("Erro ao deletar gênero na camada de negócios.", ex);
            }
        }
    }
}
