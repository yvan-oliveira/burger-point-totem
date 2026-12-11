# BurgerPoint Totem

### Sistema de Autoatendimento para Lanchonetes

Projeto desenvolvido individualmente, desde a concepção até a implementação, como parte do meu processo de aprendizado em desenvolvimento de sistemas.

**Orientações:** Para executar o projeto corretamente, consulte as instruções de instalação, configuração e utilização descritas neste README.

## Objetivo do Projeto

O BurgerPoint é um projeto acadêmico desenvolvido com o objetivo de simular um sistema de totem de autoatendimento para uma lanchonete.

A proposta é permitir que o cliente consulte o cardápio, selecione produtos, escolha quantidades, monte seu pedido e finalize a compra sem depender de um atendente.

Durante o desenvolvimento, o projeto busca reforçar os conhecimentos adquiridos em C#, Windows Forms, Programação Orientada a Objetos, UserControls, eventos e integração com banco de dados.

Além disso, proporcionou a oportunidade de aprender e aplicar conceitos que não haviam sido abordados diretamente no curso, como o uso de **User Secrets** para armazenar credenciais fora do código-fonte e o armazenamento e gerenciamento de caminhos de imagens no banco de dados.

O desenvolvimento também busca estimular a autonomia, a resolução de problemas e a capacidade de pesquisar e aplicar novas soluções durante a construção de uma aplicação desktop.

## Tecnologias e Ferramentas Utilizadas

### Linguagens e Frameworks
- **C#** — Linguagem utilizada no desenvolvimento da aplicação.
- **.NET 8** — Plataforma utilizada para executar e desenvolver os projetos.
- **Windows Forms** — Tecnologia utilizada na construção das interfaces gráficas.

### Banco de Dados
- **MariaDB** — Sistema de gerenciamento de banco de dados relacional utilizado para armazenar os dados da aplicação.
- **MySQL Workbench** — Ferramenta utilizada para administrar o banco de dados e executar scripts SQL.
- **MySqlConnector** — Biblioteca .NET utilizada para estabelecer a comunicação entre a aplicação C# e o MariaDB.

### Ferramentas e Configurações
- **Visual Studio** — Ambiente de desenvolvimento utilizado para escrever, executar e depurar o código.
- **Git e GitHub** — Utilizados para controle de versão e hospedagem do repositório.
- **User Secrets** — Recurso utilizado para armazenar a string de conexão fora do código-fonte.

## Clonando e Abrindo o Projeto

Siga os passos abaixo para baixar o repositório do GitHub e abrir a solução no Visual Studio.

### 1. Escolher o local de instalação

Primeiramente, escolha uma pasta no seu computador onde deseja armazenar o projeto.

Abra essa pasta pelo Explorador de Arquivos do Windows e clique com o botão direito em uma área vazia.

### 2. Abrir o Git Bash

No menu de contexto, siga uma das opções disponíveis:

- **Windows 11:** clique em `Mostrar mais opções` e selecione `Open Git Bash here`.
- **Outras versões:** selecione diretamente `Open Git Bash here`, caso esteja disponível.

Isso abrirá o Git Bash diretamente no diretório escolhido.

### 3. Clonar o repositório

Com o Git Bash aberto, execute o comando:

```bash
git clone https://github.com/yvan-oliveira/burger-point-totem.git
```

Esse comando baixa todos os arquivos do repositório e cria automaticamente uma pasta chamada `burger-point-totem` no local escolhido.

### 4. Acessar a pasta do projeto

Após executar o comando, feche o Git Bash e retorne ao Explorador de Arquivos.

No local escolhido inicialmente, você encontrará a pasta `burger-point-totem`. Abra-a com dois cliques.

### 5. Abrir a solução no Visual Studio

Dentro da pasta `burger-point-totem`, localize o arquivo:

`BurgerPointTotem.slnx`

Dê **dois cliques com o botão esquerdo do mouse** sobre ele para abrir a solução no Visual Studio.

A solução contém os projetos Front-end e Back-end do BurgerPoint.

### 6. Próximas configurações

Com o projeto aberto, siga as demais instruções deste README para:

- Configurar o banco de dados utilizando o MySQL Workbench.
- Configurar a string de conexão utilizando User Secrets.

Após concluir essas etapas, o ambiente estará configurado para executar o projeto.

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

No terminal do Visual Studio Code, certifique-se de que o diretório atual seja o do projeto responsável pela conexão com o banco de dados.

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

## Execução e Capturas de Tela

Após concluir as configurações anteriores, execute o projeto pelo Visual Studio.

Abaixo estão algumas capturas de tela que demonstram o funcionamento da aplicação:

### Cardápio
Exibe os produtos disponíveis para seleção.

<img width="1133" height="794" alt="Captura de tela 2026-12-11 130349" src="https://github.com/user-attachments/assets/134723ba-528c-49a3-a464-6c22f725754b" />

### Pedido Montado
Demonstra a inclusão de produtos, filtro sendo aplicado, alteração de quantidades e atualização do valor total.

<img width="1135" height="784" alt="image" src="https://github.com/user-attachments/assets/6b54cf03-8baf-489a-9eca-dc418f821fc7" />

### Confirmação da Venda
Apresenta a confirmação após a finalização e o registro do pedido no banco de dados.

<img width="1130" height="790" alt="Captura de tela 2026-12-11 131840" src="https://github.com/user-attachments/assets/105017e0-a2f6-4f03-93ee-bdb1bcce9367" />

## Tabela de Pedido

<img width="225" height="54" alt="Captura de tela 2026-12-11 132003" src="https://github.com/user-attachments/assets/ed7f9053-a253-4136-a422-7159998d3d88" />

## Tabela de itens_pedidos

<img width="387" height="189" alt="Captura de tela 2026-12-11 131946" src="https://github.com/user-attachments/assets/31a16899-f1ad-45e6-a095-4ea552648a97" />



