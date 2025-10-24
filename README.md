# URL Shortener - ASP.NET Core MVC

## Descrição do Projeto

Este projeto é uma aplicação web de um "Encurtador de URL" desenvolvida utilizando **ASP.NET Core8.0** e **Entity Framework Core 9.0.9**. Ele permite aos usuários transformar URLs logas em links curtos e fáceis de compartilhar, além de fornecer um redirecionamento rápido para o destino original.

## Funcionalidades

*   **Encurtamento de URL:** Criação de códigos curtos exclusivos para URLs longas.
*   **Redirecionamento Rápido:** Redirecionamento direto do código curto para a URL original.
*   **Persistência de Dados:** Utiliza **MySQL** como banco de dados para armazenar os links.
*   **Controle de Cliques:** Para cada redirecionamento de URL é contabilzado no banco de dados.

## Tecnologias Utilizadas

*   **Backend:**
    *   ASP.NET Core 8.0
    *   C#
    *   Entity Framework Core 9.0.9
    *   MySQL (via Pomelo.EntityFrameworkCore.MySql 9.0.0)
*   **Frontend:**
    *   HTML5, CSS3, JavaScript
    *   Bootstrap 5
    *   jQuery
    *   jQuery Validation e Unobtrusive Validation
*   **Ferramentas:**
    *   Visual Studio
    *   Git

## Como Instalar e Rodar o Projeto

Siga os passos abaixo para configurar e executar o projeto em sua máquina local:

### Pré-requisitos

Certifique-se de ter os seguintes softwares instalados:

*   [.NET SDK 8.0](https://dotnet.microsoft.com/download/dotnet/8.0)
*   [MySQL Server](https://dev.mysql.com/downloads/mysql/)
*   [Visual Studio](https://visualstudio.microsoft.com/vs/) (recomendado) ou [Visual Studio Code](https://code.visualstudio.com/) com a extensão C#.

### Configuração do Banco de Dados

1.  Crie um banco de dados MySQL. Você pode usar um cliente MySQL como o MySQL Workbench ou o terminal.
2.  Atualize a string de conexão no arquivo `appsettings.json` (ou `appsettings.Development.json`) do projeto `ControleEstoqueAspNetEF` para apontar para o seu servidor MySQL. Exemplo:

    ```json
    {
      "ConnectionStrings": {
        "DefaultConnection": "Server=localhost;Port=3306;Database=nome_do_seu_banco;Uid=seu_usuario;Pwd=sua_senha;"
      },
      "Logging": {
        "LogLevel": {
          "Default": "Information",
          "Microsoft.AspNetCore": "Warning"
        }
      },
      "AllowedHosts": "*"
    }
    ```

3.  Abra o terminal na pasta raiz do projeto (`ControleEstoqueAspNetEF/ControleEstoqueAspNetEF/ControleEstoqueAspNetEF/`) e aplique as migrações do Entity Framework Core para criar o esquema do banco de dados:

    ```bash
    dotnet ef database update
    ```

### Executando a Aplicação

1.  Abra o projeto no Visual Studio ou Visual Studio Code.
2.  No Visual Studio, pressione `F5` ou clique no botão 

"Executar" para iniciar a aplicação.
3.  Se estiver usando o terminal, navegue até a pasta raiz do projeto (`short-link-aspnet/short-link-aspnet`) e execute:

    ```bash
    dotnet run
    ```

    A aplicação estará disponível em `https://localhost:7000` (ou outra porta configurada).

## Contribuição

Contribuições são bem-vindas! Se você tiver sugestões, melhorias ou encontrar algum bug, sinta-se à vontade para abrir uma *issue* ou enviar um *pull request*.

## Autor

[Octávio Augusto Campos Ribeiro/https://www.linkedin.com/in/octavio-augusto-7b3501325/]

---
