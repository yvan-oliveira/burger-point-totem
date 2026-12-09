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
        public static int InserirPedidoComRetornoId(Pedido pedido)
        {
            string sql = "sp_inserir_pedido";
            using (var cmd = new MySqlCommand(sql))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@p_data_hora", pedido.DataHora);
                cmd.Parameters.AddWithValue("@p_valor_total", pedido.ValorTotal);

                return Banco.ExecutarComandoRetornandoId(cmd);
            }
        }
    }
}
