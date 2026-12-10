using BackBurgerPointTotem.Model;
using backUrbanPark.Repository;
using MySqlConnector;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BackBurgerPointTotem.Repository
{
    public class ItemPedidoRepository
    {
        public static MySqlCommand CriarComandoInserirItem(ItemPedido item)
        {
            var cmd = new MySqlCommand("sp_inserir_item_pedido");
            cmd.CommandType = CommandType.StoredProcedure;

            // o id do pedido ainda não existe, o Banco troca pelo valor real
            cmd.Parameters.AddWithValue("@p_id_pedido", 0);
            cmd.Parameters.AddWithValue("@p_id_produto", item.ProdutoId);
            cmd.Parameters.AddWithValue("@p_quantidade", item.Quantidade);
            cmd.Parameters.AddWithValue("@p_preco_unitario", item.PrecoUnitario);
            cmd.Parameters.AddWithValue("@p_subtotal", item.Subtotal);

            return cmd;
        }
    }
}
