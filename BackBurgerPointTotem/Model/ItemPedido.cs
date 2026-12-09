using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BackBurgerPointTotem.Model
{
    public class ItemPedido
    {
        private int _id;
        private int _pedidoId;
        private int _produtoId;
        private int _quantidade;
        private decimal _precoUnitario;
        private decimal _subtotal;

        public int Id { get => _id; set => _id = value; }
        public int PedidoId { get => _pedidoId; set => _pedidoId = value; }
        public int ProdutoId { get => _produtoId; set => _produtoId = value; }
        public int Quantidade { get => _quantidade; set => _quantidade = value; }
        public decimal PrecoUnitario { get => _precoUnitario; set => _precoUnitario = value; }
        public decimal Subtotal { get => _subtotal; set => _subtotal = value; }

        public ItemPedido(int pedidoId, int produtoId, int quantidade, decimal precoUnitario, decimal subtotal)
        {
            PedidoId = pedidoId;
            ProdutoId = produtoId;
            Quantidade = quantidade;
            PrecoUnitario = precoUnitario;
            Subtotal = subtotal;
        }

        public ItemPedido(int id, int pedidoId, int produtoId, int quantidade, decimal precoUnitario, decimal subtotal)
        {
            Id = id;
            PedidoId = pedidoId;
            ProdutoId = produtoId;
            Quantidade = quantidade;
            PrecoUnitario = precoUnitario;
            Subtotal = subtotal;
        }
    }
}
