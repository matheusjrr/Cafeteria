using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cafeteria.ML.Produto
{
    public class Produto

    {

        public int Id { get; set; }

        public string Nome { get; set; }

        public decimal Preco { get; set; }

        public TipoProdutoEnum Tipo { get; set; }

        public string Descricao { get; set; }

        public int GeneroId { get; set; }

        public string NomeGenero { get; set; }

        public bool TemGluten { get; set; }

        public string TipoBebida { get; set; }

        public string ImagemPath { get; set; }

        public DateTime DataCadastro { get; set; }


        public Produto(int id, string nome, decimal preco, TipoProdutoEnum tipo, string descricao, int generoId, bool temGluten, string tipoBebida, string imagemPath, DateTime dataCadastro)
        {
            Id = id;
            Nome = nome;
            Preco = preco;
            Tipo = tipo;
            Descricao = descricao;
            GeneroId = generoId;
            TemGluten = temGluten;
            TipoBebida = tipoBebida;
            ImagemPath = imagemPath;
            DataCadastro = dataCadastro;
        }
    }
}
