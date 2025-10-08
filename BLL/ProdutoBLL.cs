using Cafeteria.DAL;
using Cafeteria.ML.Produto;
using System;
using System.Collections.Generic;

namespace Cafeteria.BLL
{
    public class ProdutoBLL
    {
        public static List<Produto> ListarProdutos()
        {
            try
            {
                var produtos = ProdutoDAL.GetProdutos();

                // Preenche o nome do gênero para cada produto
                foreach (var produto in produtos)
                {
                    try
                    {
                        produto.NomeGenero = GeneroBLL.GetGeneroById(produto.GeneroId).Nome;
                    }
                    catch
                    {
                        produto.NomeGenero = "Gênero não encontrado";
                    }
                }

                return produtos;
            }
            catch (Exception ex)
            {
                throw new Exception("Erro ao buscar produtos na camada de negócios.", ex);
            }
        }

        public static Produto GetProdutoById(int id)
        {
            if (id <= 0)
                throw new ArgumentException("O ID do produto deve ser maior que zero.");

            try
            {
                var produto = ProdutoDAL.GetProdutoById(id);

                if (produto == null)
                    throw new Exception("Produto não encontrado.");

                try
                {
                    produto.NomeGenero = GeneroBLL.GetGeneroById(produto.GeneroId).Nome;
                }
                catch
                {
                    produto.NomeGenero = "Gênero não encontrado";
                }

                return produto;
            }
            catch (Exception ex)
            {
                throw new Exception("Erro ao buscar produto na camada de negócios.", ex);
            }
        }

        public static void CriarProduto(string nome, decimal preco, int tipo, string descricao, int generoId, bool temGluten, string tipoBebida, string imagemPath, DateTime dataCadastro)
        {
            try
            {
                ProdutoDAL.CreateProduto(nome, preco, tipo, descricao, generoId, temGluten, tipoBebida, imagemPath, dataCadastro);
            }
            catch (Exception ex)
            {
                throw new Exception("Erro ao criar produto na camada de negócios.", ex);
            }
        }

        public static void AtualizarProduto(int id, string nome, decimal preco, int tipo, string descricao, int generoId, bool temGluten, string tipoBebida, string imagemPath, DateTime dataCadastro)
        {
            try
            {
                ProdutoDAL.UpdateProduto(id, nome, preco, tipo, descricao, generoId, temGluten, tipoBebida, imagemPath, dataCadastro);
            }
            catch (Exception ex)
            {
                throw new Exception("Erro ao atualizar produto na camada de negócios.", ex);
            }
        }

        public static void DeletarProduto(int id)
        {
            if (id <= 0)
                throw new ArgumentException("O ID do produto deve ser maior que zero.");

            try
            {
                ProdutoDAL.DeleteProduto(id);
            }
            catch (Exception ex)
            {
                throw new Exception("Erro ao deletar produto na camada de negócios.", ex);
            }
        }
    }
}
