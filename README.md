# shopflow-orders

[![ci](https://github.com/adrianodtra/shopflow-orders/actions/workflows/ci.yml/badge.svg?branch=main)](https://github.com/adrianodtra/shopflow-orders/actions/workflows/ci.yml)
[![quality gate](https://sonarcloud.io/api/project_badges/measure?project=adrianodtra_shopflow-orders&metric=alert_status)](https://sonarcloud.io/summary/new_code?id=adrianodtra_shopflow-orders)

Serviço de pedidos do **ShopFlow**, uma plataforma de pedidos com pagamento dividida em microsserviços. Cuida da criação, do ciclo de vida e da consulta dos pedidos.

É também a referência de **Clean Architecture, DDD e CQRS** para os outros backends do ecossistema.

> **Em construção.** O domínio está sendo escrito; ainda não há endpoints, banco nem mensageria. O plano completo está no [roadmap](docs/ROADMAP.md).

## Arquitetura

As setas mostram quem depende de quem:

```mermaid
flowchart LR
    Api --> Application
    Api -. só para injeção de dependência .-> Infrastructure
    Infrastructure --> Application
    Application --> Domain
    Domain --> SharedKernel
```

| Projeto | Papel |
|---|---|
| `Orders.SharedKernel` | tipos base do domínio, como entidade, evento e resultado |
| `Orders.Domain` | regras de negócio puras, sem framework |
| `Orders.Application` | casos de uso: commands e queries |
| `Orders.Infrastructure` | banco, mensageria e o que mais for externo |
| `Orders.Api` | endpoints HTTP e montagem da aplicação |

## Como rodar

Precisa do [SDK do .NET 10](https://dotnet.microsoft.com/download/dotnet/10.0).

```powershell
dotnet run --project src/Orders.Api
```

A Api sobe em `http://localhost:5001`. Ainda não há endpoints, então toda rota responde 404.

## Como testar

```powershell
dotnet test
```

| Projeto | O que cobre |
|---|---|
| `Orders.Domain.UnitTests` | regras do domínio |
| `Orders.Application.UnitTests` | casos de uso, com dependências simuladas |
| `Orders.IntegrationTests` | banco e mensageria |
| `Orders.Api.FunctionalTests` | a Api de ponta a ponta |
| `Orders.ArchitectureTests` | regra de dependência entre as camadas |

Os testes chegam junto com cada funcionalidade, então alguns projetos ainda estão vazios. Os do SharedKernel ficam em `Orders.Domain.UnitTests`.

## Qualidade

Qualquer aviso do compilador ou dos analyzers quebra o build. O CI roda format, build e testes em cada PR. Para conferir a formatação antes do push:

```powershell
dotnet format --verify-no-changes
```

## Documentação

- [Roadmap](docs/ROADMAP.md): marcos e o que entra em cada PR
- [Convenções](docs/CONVENCOES.md): padrões e contratos comuns a todos os serviços
- [Glossário](docs/GLOSSARIO.md): os termos do negócio e seus nomes no código
- [ADRs](docs/adr/): decisões de arquitetura e seus motivos
- [Uso de IA](docs/USO-DE-IA.md): o que a IA propôs, o que foi aceito ou recusado e onde ela errou
