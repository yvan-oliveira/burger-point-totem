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
    public class PedidoRepository
    {
        public static int InserirPedidoCompleto(Pedido pedido, List<ItemPedido> itens)
        {
            var cmdPedido = new MySqlCommand("sp_inserir_pedido");
            cmdPedido.CommandType = CommandType.StoredProcedure;
            cmdPedido.Parameters.AddWithValue("@p_data_hora", pedido.DataHora);
            cmdPedido.Parameters.AddWithValue("@p_valor_total", pedido.ValorTotal);

            var cmdsItens = new List<MySqlCommand>();

            foreach (var item in itens)
            {
                cmdsItens.Add(ItemPedidoRepository.CriarComandoInserirItem(item));
            }

            return Banco.ExecutarPedidoComItens(cmdPedido, cmdsItens);
        }
    }
}
