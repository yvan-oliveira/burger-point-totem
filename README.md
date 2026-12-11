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
