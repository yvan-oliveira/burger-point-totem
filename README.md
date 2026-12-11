## Configuração do Banco de Dados

O projeto disponibiliza um script SQL responsável por criar e configurar automaticamente o banco de dados `burgerpoint`, incluindo suas tabelas, procedures, relacionamentos e produtos iniciais.

### 1. Abrir o MySQL Workbench

Abra o MySQL Workbench e conecte-se ao servidor MariaDB local.

Certifique-se de que o servidor esteja em execução e que o usuário utilizado possua as permissões necessárias para criar bancos de dados, tabelas e procedures.

### 2. Abrir o script SQL

No MySQL Workbench:

1. Acesse **File → Open SQL Script**.
2. Localize e selecione o arquivo `burgerpoint.sql` disponibilizado no repositório.
3. Aguarde o carregamento do script no editor SQL.

### 3. Executar o script

Com o script aberto, clique no ícone de **raio (Execute)** para executar todas as instruções SQL.

O script realizará automaticamente as seguintes operações:

- Criará o banco de dados `burgerpoint`.
- Criará as tabelas `produtos`, `pedidos` e `itens_pedido`.
- Criará as procedures necessárias para as operações do sistema.
- Inserirá 10 produtos iniciais na tabela `produtos`.
- Configurará as chaves primárias (PK), chaves estrangeiras (FK) e o `AUTO_INCREMENT`.

### 4. Verificar a criação do banco

Após a execução:

1. Localize a seção **Schemas**, no painel esquerdo.
2. Clique no botão de atualização para atualizar a lista de bancos.
3. Localize o banco `burgerpoint`.
4. Expanda as opções **Tables** e **Stored Procedures** para conferir os objetos criados.

**Atenção:** O script executa `DROP DATABASE IF EXISTS` antes de criar o banco novamente. Isso significa que, caso o banco `burgerpoint` já exista, ele será completamente excluído, incluindo todas as tabelas, procedures e dados armazenados. Em seguida, o banco será recriado com sua estrutura e os produtos iniciais.

Após a execução e a verificação, o banco de dados estará pronto para ser utilizado pela aplicação.

## Configuração do User Secrets

É necessário reconfigurar a string de conexão porque o User Secrets armazena as credenciais localmente, e cada ambiente pode possuir configurações diferentes de acesso ao banco de dados.

O processo é simples e exige apenas alguns comandos, pois o projeto já está previamente configurado para utilizar User Secrets.

### 1. Restaurar os pacotes

No terminal, certifique-se de que o diretório atual seja o do projeto responsável pela conexão com o banco de dados.

```bash
dotnet restore
```

Esse comando restaura automaticamente as dependências NuGet necessárias para executar o projeto.

### 2. Configurar a string de conexão

Execute o comando abaixo, substituindo os valores pelos dados do seu MariaDB:

```bash
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=SEU_SERVIDOR;Port=SUA_PORTA;Database=burgerpoint;Uid=SEU_USUARIO;Pwd=SUA_SENHA;SslMode=None;Connection Timeout=15"
```

Esse comando cadastra ou atualiza a string de conexão no armazenamento local do User Secrets.

### 3. Verificar a configuração

Para conferir se a string foi cadastrada corretamente:

```bash
dotnet user-secrets list
```

Esse comando lista os segredos cadastrados no projeto.

### 4. Recuperação da string no C#

A aplicação já está configurada para recuperar automaticamente a string de conexão através do seguinte código:

```csharp
private static readonly IConfiguration configuracao =
    new ConfigurationBuilder()
        .AddUserSecrets<Program>()
        .Build();

private static readonly string stringDeConexao =
    configuracao.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException(
        "String de conexão não encontrada."
    );
```

O método `AddUserSecrets<Program>()` carrega os segredos locais, enquanto `GetConnectionString("DefaultConnection")` recupera a string cadastrada. Caso a string não seja encontrada, uma `InvalidOperationException` será lançada, informando que a conexão não foi configurada.

Após realizar essas etapas, está tudo pronto e a aplicação já pode ser executada normalmente.
