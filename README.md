<h1 align="center">🚗 Car API · xUnit</h1>

<p align="center">
  API mínima em .NET 8 usada como laboratório de testes unitários com xUnit.
</p>

<p align="center">
  <img alt=".NET 8" src="https://img.shields.io/badge/.NET-8-512BD4?style=for-the-badge&logo=dotnet&logoColor=white"/>
  <img alt="C#" src="https://img.shields.io/badge/C%23-12-239120?style=for-the-badge&logo=csharp&logoColor=white"/>
  <img alt="xUnit" src="https://img.shields.io/badge/testes-xUnit-22C55E?style=for-the-badge"/>
  <img alt="SQLite" src="https://img.shields.io/badge/SQLite-003B57?style=for-the-badge&logo=sqlite&logoColor=white"/>
</p>

---

## 📖 Sobre

Projeto de estudo focado em **como testar**, e não no tamanho do domínio. A API cadastra e consulta carros; o valor está na suíte de testes, que cobre entidade, handler e serviço de forma isolada, com dublês de teste e dados gerados.

## 🧪 O que é testado

| Alvo | Testes | O que demonstra |
|---|:---:|---|
| Entidade `Car` | 5 | Construtores, `[Fact]` e `[Theory]`, dados fixos e dados gerados com Bogus |
| `AddCarCommandHandler` | 2 | Fluxo feliz e chassi inválido, com dependências simuladas pelo NSubstitute |
| `CarChassiValidatorService` | 2 | Serviço assíncrono, incluindo verificação de tempo de resposta |
| `InvalidChassiException` | 1 | Exceção de domínio e sua mensagem |

Os nomes seguem o padrão `Metodo_DadoCenario_EntaoResultado`, e as asserções usam FluentAssertions.

## ✨ Funcionalidades da API

- ➕ Cadastro de carro, com validação de chassi por um serviço externo simulado
- 🔎 Consulta de carro por id
- ⚠️ Retorno `409 Conflict` quando o chassi é inválido

## 🏗️ Estrutura

```text
CarApi/
├── Controllers/   Endpoints (Minimal APIs)
├── Handlers/      Commands, queries e handlers (MediatR)
├── Services/      Validação de chassi
├── Entities/      Entidade Car
└── Db/            DbContext e configurações (SQLite)
CarApi.Tests/
├── Entities/      Testes da entidade
├── Handlers/      Testes de handlers e exceções
└── Services/      Testes do serviço de validação
```

## 🛠️ Tecnologias

| Item | Tecnologias |
|---|---|
| Linguagem e runtime | C# · .NET 8 |
| API | ASP.NET Core Minimal APIs · MediatR |
| Persistência | Entity Framework Core · SQLite |
| Testes | xUnit · NSubstitute · FluentAssertions · Bogus |

## 🚀 Como executar

```bash
git clone https://github.com/tallesvini/car-api-xunit.git
cd car-api-xunit

# Testes
dotnet test

# API
dotnet run --project CarApi
```

## 🗺️ Próximos passos

- [ ] Testes de integração com `WebApplicationFactory`
- [ ] Relatório de cobertura no pipeline
- [ ] Pipeline de CI executando os testes a cada push

## 👤 Autor

**Talles Vinicius** · [GitHub](https://github.com/tallesvini) · [LinkedIn](https://www.linkedin.com/in/tallesvinicius/)
