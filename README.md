# Rede Raízes do Nordeste

Sistema backend para gerenciamento de uma rede de franquias de culinária nordestina brasileira.

Projeto acadêmico desenvolvido como parte do curso de Análise e Desenvolvimento de Sistemas da UNINTER.

## Sobre o projeto

O Rede Raízes do Nordeste tem como objetivo oferecer uma solução para o gerenciamento de uma rede de franquias de culinária nordestina, centralizando operações como gerenciamento de unidades, produtos, cardápios, pedidos, pagamentos e controle de estoque.

A aplicação está sendo desenvolvida como uma API REST utilizando C# e .NET, com foco em organização arquitetural, boas práticas de desenvolvimento, segurança e manutenibilidade.

## Autor

**Willian Cruz Fogaça**

- LinkedIn: [linkedin.com/in/willcfogaca](https://www.linkedin.com/in/willcfogaca)
- E-mail: wilcruzfpro@gmail.com

## Tecnologias previstas

| Tecnologia | Finalidade |
|---|---|
| C# / .NET 9 | Desenvolvimento da aplicação |
| ASP.NET Core | Construção da API REST |
| Entity Framework Core | Mapeamento objeto-relacional |
| SQL Server 2022 | Banco de dados relacional |
| Docker | Containerização da aplicação |
| Docker Compose | Orquestração do ambiente local |
| JWT Bearer | Autenticação e autorização |
| Swagger / OpenAPI | Documentação da API |

## Arquitetura

O projeto utiliza uma arquitetura monolítica organizada com os princípios de Domain-Driven Design (DDD), separando responsabilidades em quatro projetos principais:

- **Domain:** entidades, objetos de valor, regras de negócio e contratos do domínio.
- **Application:** casos de uso, serviços de aplicação e interfaces necessárias à execução das operações.
- **Infrastructure:** persistência de dados, repositórios e implementações de serviços externos.
- **API:** endpoints HTTP, configuração da aplicação, autenticação e autorização.

## Estrutura da solução

```text
RaizesNordeste/
├── src/
│   ├── RaizesDoNordeste.Api/
│   ├── RaizesDoNordeste.Application/
│   ├── RaizesDoNordeste.Domain/
│   └── RaizesDoNordeste.Infrastructure/
│
├── tests/
├── docs/
├── Dockerfile
├── compose.yaml
├── .dockerignore
├── .env.example
├── .gitignore
├── Directory.Build.props
├── Directory.Packages.props
├── global.json
├── README.md
└── RaizesNordeste.sln
```

## Pré-requisitos

- [Git](https://git-scm.com/)
- [Docker Desktop](https://www.docker.com/products/docker-desktop/)

O Docker Desktop deve estar instalado e em execução.

O SDK do .NET 9 é recomendado para desenvolvimento local.

## Como executar

### 1. Clonar o repositório

```bash
git clone https://github.com/Will-Fogaca/raizes-do-nordeste.git
```

Acesse a pasta do projeto:

```bash
cd raizes-do-nordeste
```

### 2. Configurar as variáveis de ambiente

Crie o arquivo `.env` utilizando o modelo disponibilizado:

```cmd
copy .env.example .env
```

Abra o arquivo `.env` e configure as variáveis necessárias, principalmente a senha do SQL Server.

```dotenv
ASPNETCORE_ENVIRONMENT=Development

SQLSERVER_PORT=1433
SQLSERVER_DATABASE=RaizesNordesteDb
SQLSERVER_USER=sa
SQLSERVER_PASSWORD=SuaSenhaForteAqui
```

Utilize uma senha forte que atenda aos requisitos do SQL Server.

### 3. Executar a aplicação

Na raiz do projeto, execute:

```bash
docker compose up --build -d
```

O Docker Compose será responsável por construir a imagem da API e iniciar os containers da aplicação e do SQL Server.

Na primeira execução, a construção das imagens pode levar alguns minutos.

### 4. Acessar a aplicação

Após a inicialização dos containers, a API estará disponível em:

```text
http://localhost:8080
```

A porta `1433` será utilizada pelo SQL Server.

Os endpoints da API podem ser testados utilizando ferramentas como:

- [Postman](https://www.postman.com/)
- [Insomnia](https://insomnia.rest/)

### 5. Encerrar a aplicação

Para parar e remover os containers:

```bash
docker compose down
```

Os dados do SQL Server são preservados no volume Docker.

Para remover também os dados persistidos:

```bash
docker compose down -v
```

**Atenção:** o segundo comando apaga os dados armazenados no banco de dados.

## Status do projeto

Em desenvolvimento.