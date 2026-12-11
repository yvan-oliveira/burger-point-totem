using BackBurgerPointTotem;
using Microsoft.Extensions.Configuration;
using MySqlConnector;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;

namespace backUrbanPark.Repository;

public static class Banco
{
    // String de conexão com os dados do servidor MySQL/MariaDB

    private static readonly IConfiguration configuracao =
        new ConfigurationBuilder()
            .AddUserSecrets<Program>()
            .Build();

    private static readonly string stringDeConexao =
        configuracao.GetConnectionString("DefaultConnection")
        ?? throw new InvalidOperationException(
            "String de conexão não encontrada."
        );
    /// <summary>
    /// Testa a conexão com o banco de dados e exibe a versão atual.
    /// </summary>
    public static void TestarConexao()
    {
        // O bloco 'using' garante que a conexão será fechada e descartada da memória automaticamente
        using (var connection = new MySqlConnection(stringDeConexao))
        {
            try
            {
                Console.WriteLine("Tentando conectar ao banco de dados...");

                // Abre a conexão com o servidor
                connection.Open();

                Console.WriteLine("Conexão bem sucedida!");

                // Executa um comando simples para descobrir a versão do banco
                using (var command = new MySqlCommand("SELECT VERSION();", connection))
                {
                    string? version = command.ExecuteScalar()?.ToString();
                    Console.WriteLine($"Versão do Servidor: {version}");
                }
            }
            catch (MySqlException ex)
            {
                Console.WriteLine("Erro ao conectar no banco de dados.");
                Console.WriteLine(ex.Message);
            }
        }
    }

    /// <summary>
    /// Executa o comando do pedido e os comandos dos itens na mesma transação.
    /// Retorna o id do pedido ou -1 se algo falhar (nesse caso nada é gravado).
    /// </summary>
    public static int ExecutarPedidoComItens(MySqlCommand cmdPedido, List<MySqlCommand> cmdsItens)
    {
        using (var conexao = new MySqlConnection(stringDeConexao))
        {
            try
            {
                conexao.Open();

                using (var transacao = conexao.BeginTransaction())
                {
                    // 1) pedido
                    cmdPedido.Connection = conexao;
                    cmdPedido.Transaction = transacao;

                    int idPedido = Convert.ToInt32(cmdPedido.ExecuteScalar());

                    if (idPedido <= 0)
                    {
                        return -1; // sem Commit, nada é gravado
                    }

                    // 2) itens, usando o id que acabou de ser gerado
                    foreach (var cmdItem in cmdsItens)
                    {
                        cmdItem.Connection = conexao;
                        cmdItem.Transaction = transacao;
                        cmdItem.Parameters["@p_id_pedido"].Value = idPedido;

                        cmdItem.ExecuteNonQuery();
                    }

                    // 3) só chega aqui se tudo deu certo
                    transacao.Commit();
                    return idPedido;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erro de Banco de Dados: {ex.Message}");
                return -1;
            }
        }
    }

    /// <summary>
    /// Executa consultas (SELECT) e retorna um leitor de dados (MySqlDataReader).
    /// </summary>
    public static MySqlDataReader ExecutarConsulta(MySqlCommand command)
    {
        // ATENÇÃO: Aqui NÃO usamos o 'using' na conexão porque precisamos que ela 
        // continue aberta enquanto a tela/classe externa estiver lendo os dados linha por linha.
        var conexao = new MySqlConnection(stringDeConexao);
        command.Connection = conexao;

        try
        {
            conexao.Open();

            // O CommandBehavior.CloseConnection fecha a conexão automaticamente 
            // assim que o leitor de dados for fechado lá no código que chamou este método.
            return command.ExecuteReader(CommandBehavior.CloseConnection);
        }
        catch (MySqlException ex)
        {
            // Se der erro ao abrir, fechamos a conexão manualmente para liberar a memória
            conexao.Dispose();
            Console.WriteLine($"Erro na leitura do banco de dados: {ex.Message}");

            // Relança o erro para que a aplicação saiba que a consulta falhou
            throw;
        }
    }
}