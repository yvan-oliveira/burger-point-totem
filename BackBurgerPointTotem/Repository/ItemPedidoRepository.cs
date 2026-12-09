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
        public static int InserirItemPedido(ItemPedido item)
        {
            string sql = "sp_inserir_item_pedido";

            using (var cmd = new MySqlCommand(sql))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@p_id_pedido", item.PedidoId);
                cmd.Parameters.AddWithValue("@p_id_produto", item.ProdutoId);
                cmd.Parameters.AddWithValue("@p_quantidade", item.Quantidade);
                cmd.Parameters.AddWithValue("@p_preco_unitario", item.PrecoUnitario);
                cmd.Parameters.AddWithValue("@p_subtotal", item.Subtotal);

                return Banco.ExecutarComando(cmd);
            }
        }
    }
}
