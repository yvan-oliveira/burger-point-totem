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
    public class ProdutoRepository
    {
        public static Produto? ListarProdutoPorId(int id)
        {
            string sql = "sp_listar_produto_por_id";

            using (var cmd = new MySqlCommand(sql))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@p_id", id);

                using (var reader = Banco.ExecutarConsulta(cmd))
                {
                    Produto produtoBanco = MapearProduto(reader);
                }
            }
            return null;
        }

        public static List<Produto> ListarTodosProdutos()
        {
            string sql = "sp_listar_todos_produtos";

            List<Produto> produtos = new List<Produto>();

            using (var cmd = new MySqlCommand(sql))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                using (var reader = Banco.ExecutarConsulta(cmd))
                {
                    while (reader.Read())
                    {
                        produtos.Add(MapearProduto(reader));
                    }
                }
            }
            return produtos;
        }

        public static Produto MapearProduto(MySqlDataReader reader)
        {
            // Removemos o if(reader.Read()) daqui, pois o while externo já fez o Read()
            int id = reader.GetInt32("id");
            string nome = reader.GetString("nome");
            string descricao = reader.GetString("descricao");
            decimal preco = reader.GetDecimal("preco");
            string categoria = reader.GetString("categoria");
            string? imagemUrl = reader.IsDBNull(reader.GetOrdinal("imagem_url")) ? null : reader.GetString("imagem_url");

            return new Produto(id, nome, descricao, preco, categoria, imagemUrl);
        }
    }
}