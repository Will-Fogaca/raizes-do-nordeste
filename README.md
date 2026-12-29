# Rede Raízes do Nordeste

Sistema backend para gerenciamento de uma rede de franquias de culinária nordestina brasileira.

Projeto acadêmico desenvolvido como parte do curso de Análise e Desenvolvimento de Sistemas da UNINTER.

## Sobre o projeto

O Rede Raízes do Nordeste tem como objetivo oferecer uma solução para o gerenciamento de uma rede de franquias de culinária nordestina, centralizando operações como gerenciamento de unidades, produtos, cardápios, pedidos, pagamentos e controle de estoque.

A aplicação está sendo desenvolvida como uma API REST utilizando C# e .NET, com foco em organização arquitetural, boas práticas de desenvolvimento, segurança e manutenibilidade.

## Autor

**Willian Cruz Fogaça**

- LinkedIn: www.linkedin.com/in/willcfogaca
- E-mail: wilcruzfpro@gmail.com

## Tecnologias previstas

| Tecnologia            | Finalidade                     |
| --------------------- | ------------------------------ |
| C# / .NET 9.0          | Desenvolvimento da aplicação   |
| ASP.NET Core          | Construção da API REST         |
| Entity Framework Core | Mapeamento objeto-relacional   |
| SQL Server            | Banco de dados relacional      |
| Docker                | Containerização da aplicação   |
| Docker Compose        | Orquestração do ambiente local |
| JWT Bearer            | Autenticação e autorização     |
| Swagger / OpenAPI     | Documentação da API            |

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
│   ├── RaizesNordeste.API/
│   ├── RaizesNordeste.Application/
│   ├── RaizesNordeste.Domain/
│   └── RaizesNordeste.Infrastructure/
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

Para executar o ambiente de desenvolvimento, serão necessários:

- Git
- Docker Desktop
- Docker Compose

O SDK do .NET 9 também é recomendado para desenvolvimento local e execução dos comandos de desenvolvimento.

## Como executar

As instruções de inicialização com Docker Compose serão documentadas após a configuração do ambiente de containers.

## Status do projeto

Em desenvolvimento.