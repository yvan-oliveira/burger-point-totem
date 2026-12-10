using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BackBurgerPointTotem.Model
{
    public class Produto
    {
        private int _id;
        private string _nome;
        private string _descricao;
        private decimal _preco;
        private string _categoria;
        private string _imagemUrl;

        public int Id { get => _id; set => _id = value; }
        public string Nome { get => _nome; set => _nome = value; }
        public string Descricao { get => _descricao; set => _descricao = value; }
        public decimal Preco { get => _preco; set => _preco = value; }
        public string Categoria { get => _categoria; set => _categoria = value; }
        public string ImagemUrl { get => _imagemUrl; set => _imagemUrl = value; }

        public int IndiceCor { get; set; }

        public Produto(int id, string nome, string descricao, decimal preco, string categoria, string imagemUrl)
        {
            Id = id;
            Nome = nome;
            Descricao = descricao;
            Preco = preco;
            Categoria = categoria;
            ImagemUrl = imagemUrl;
        }
    }
}
