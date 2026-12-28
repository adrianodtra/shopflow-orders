# shopflow-orders — Roadmap

> Serviço de pedidos (bounded context **Ordering**) do ecossistema ShopFlow. **C# .NET 10.**
> Leia junto com `docs/CONVENCOES.md`, principalmente a **seção 8 (Clean Architecture, DDD, CQRS e Clean Code)**.

## Objetivo

Ser o **serviço de referência em Clean Architecture + DDD + CQRS** do ecossistema. É o primeiro a ficar pronto, e os outros backends seguem o mesmo desenho.

| O que o projeto demonstra | Onde aparece aqui |
|---|---|
| Microsserviço em C# .NET | o serviço inteiro |
| Clean Architecture | 4 camadas + Shared Kernel, regra de dependência testada |
| DDD | agregado `Order`, value objects, eventos de domínio, glossário, eventos de integração separados |
| CQRS | commands pelo domínio (EF Core), queries por Dapper num read model desnormalizado |
| SOLID e padrões de projeto | Repository, Unit of Work, Decorator (pipeline behaviors), Factory, Outbox, Result |
| Clean Code | analyzers, SonarCloud, checklist no PR |
| SQL / PostgreSQL, índices | migrations, índices do read model justificados com `EXPLAIN ANALYZE` |
| Testes unitários e de integração | xUnit + NSubstitute; Testcontainers (Postgres + RabbitMQ) |
| APIs REST | endpoints versionados, Problem Details, OpenAPI |
| Mensageria e consistência | Outbox na publicação, Inbox no consumo |
| Observabilidade | OpenTelemetry (traces, métricas, logs) |
| Docker e CI/CD | Dockerfile + GitHub Actions + GHCR |

## Stack

- .NET 10, ASP.NET Core Minimal APIs (endpoints agrupados por recurso)
- **Escrita:** EF Core 10 + Npgsql
- **Leitura:** **Dapper** + Npgsql
- `RabbitMQ.Client` 7.x
- FluentValidation, `Microsoft.Extensions.Http.Resilience` (Polly)
- Serilog (JSON) + OpenTelemetry .NET
- Testes: xUnit, NSubstitute, Shouldly (ou AwesomeAssertions), Testcontainers, `WebApplicationFactory`, Bogus, **NetArchTest**
- Qualidade: analyzers com `TreatWarningsAsErrors`, `dotnet format`, Coverlet, **SonarCloud**
- **Sem MediatR:** despachante e pipeline próprios (convenções, seção 9)

## Estrutura da solução

```
shopflow-orders/
├── src/
│   ├── Orders.SharedKernel/            # Entity, AggregateRoot, ValueObject, IDomainEvent, Result, Error
│   ├── Orders.Domain/
│   │   ├── Orders/
│   │   │   ├── Order.cs                # raiz do agregado
│   │   │   ├── OrderLine.cs            # entidade filha
│   │   │   ├── OrderId.cs, OrderStatus.cs
│   │   │   ├── Events/                 # OrderPlaced, OrderPaid, OrderCancelled (eventos de DOMÍNIO)
│   │   │   ├── OrderErrors.cs          # erros de negócio do agregado
│   │   │   └── IOrderRepository.cs
│   │   └── Common/                     # Money, Sku, Email, Quantity, CustomerId, PaymentId
│   ├── Orders.Application/
│   │   ├── Abstractions/
│   │   │   ├── Messaging/              # ICommand, IQuery, ICommandHandler, IQueryHandler, IDispatcher
│   │   │   ├── Behaviors/              # Logging, Validation, UnitOfWork (só commands), Metrics
│   │   │   └── Data/                   # IUnitOfWork, ISqlConnectionFactory
│   │   └── Orders/
│   │       ├── PlaceOrder/             # PlaceOrderCommand + Handler + Validator
│   │       ├── CancelOrder/
│   │       ├── ConfirmPayment/         # reage a payments.payment.approved
│   │       ├── RejectPayment/          # reage a payments.payment.failed
│   │       ├── GetOrderById/           # Query + Handler (Dapper) + OrderDetailsResponse
│   │       ├── ListCustomerOrders/     # Query + Handler (Dapper, keyset) + OrderSummaryResponse
│   │       ├── DomainEventHandlers/    # atualiza o read model; grava o evento de integração no Outbox
│   │       └── IntegrationEvents/      # contratos v1 + mapeamento domínio → integração
│   ├── Orders.Infrastructure/
│   │   ├── Persistence/
│   │   │   ├── Write/                  # OrdersDbContext, configurações EF, OrderRepository, UnitOfWork
│   │   │   └── Read/                   # SqlConnectionFactory, tabela order_summaries (migration)
│   │   ├── Outbox/, Inbox/
│   │   ├── Messaging/                  # conexão, topologia, publisher, consumers
│   │   └── DependencyInjection.cs
│   └── Orders.Api/
│       ├── Endpoints/Orders/           # um arquivo por endpoint
│       ├── Infrastructure/             # ResultExtensions (Result → Problem Details), CorrelationId middleware
│       └── Program.cs
├── tests/
│   ├── Orders.Domain.UnitTests/
│   ├── Orders.Application.UnitTests/
│   ├── Orders.IntegrationTests/        # Testcontainers
│   ├── Orders.Api.FunctionalTests/     # WebApplicationFactory + Testcontainers
│   └── Orders.ArchitectureTests/       # NetArchTest
├── docs/ (adr/, GLOSSARIO.md, ROADMAP.md, CONVENCOES.md, USO-DE-IA.md)
└── ...
```

**Testes de arquitetura obrigatórios** (NetArchTest):
- SharedKernel não referencia nenhum outro projeto;
- Domain não referencia Application, Infrastructure, Api, EF Core ou Dapper;
- Application não referencia Infrastructure, Api ou EF Core;
- todo `ICommandHandler`/`IQueryHandler` é `sealed` e `internal`; nomes terminam em `CommandHandler` / `QueryHandler`;
- entidades do domínio não têm setters públicos;
- **query handlers não dependem de `IOrderRepository`** (CQRS: a leitura não passa pelo domínio).

## Domínio (DDD tático)

**Linguagem ubíqua** (vai para o `docs/GLOSSARIO.md`):

| Negócio (PT) | Código | Definição |
|---|---|---|
| Colocar pedido | `Order.Place` / `PlaceOrder` | O cliente confirma itens e quantidades; o pedido nasce aguardando pagamento |
| Linha do pedido | `OrderLine` | Um SKU, a quantidade e o preço unitário congelado no momento do pedido |
| Aguardando pagamento | `OrderStatus.AwaitingPayment` | Estado inicial |
| Confirmar pagamento | `Order.ConfirmPayment` | Payments aprovou; o pedido fica pago |
| Cancelar | `Order.Cancel(reason, clock)` | Pelo cliente (só antes de pago) ou por pagamento recusado |

**Agregado `Order`**
- Raiz `Order`: `OrderId`, `CustomerId`, `Email`, `OrderLine`s, `Total` (`Money`, calculado), `Status`, `PlacedAt`, `PaymentId` (vazio até pagar), `PaidAt`, `CancelledAt`, `CancellationReason`.
- **Factory:** `Order.Place(customerId, email, lines, clock) : Result<Order>`. O `clock` é o `TimeProvider` do .NET. Valida as invariantes e levanta `OrderPlaced`.
- **Comportamentos:** `ConfirmPayment(paymentId, clock)`, `Cancel(reason, clock)`, cada um retornando `Result` e levantando o evento correspondente.
- **Invariantes:** ao menos 1 linha; SKU não repete (as quantidades se somam, e preços diferentes são recusados); quantidade entre 1 e 100; todas as linhas na mesma moeda; total = soma das linhas; as linhas não mudam depois de colocado.
- **Máquina de estados:** `AwaitingPayment → Paid`, `AwaitingPayment → Cancelled`. Pago e cancelado são finais: mexer num pedido pago retorna `OrderErrors.AlreadyPaid`, e confirmar um cancelado retorna `OrderErrors.AlreadyCancelled` (sem exceção).
- **Idempotência no domínio:** `ConfirmPayment` num pedido já pago com o mesmo `paymentId` é um *no-op* de sucesso; com outro `paymentId`, retorna erro. Cancelar de novo também é um *no-op*, e vale o primeiro motivo.
- **Value Objects:** `Money` (centavos `long` + `Currency`; soma de moedas diferentes é um erro), `Sku`, `Email`, `Quantity`, `CustomerId`, `PaymentId`.

**Eventos de domínio vs. de integração**
- O domínio levanta `OrderPlaced(OrderId, CustomerId, Email, IReadOnlyList<OrderLine>, Money, PlacedAt)`.
- `OrderPlacedDomainEventHandler` (Application) faz duas coisas **na mesma transação**:
  1. atualiza o read model `order_summaries`;
  2. traduz para `OrderCreatedIntegrationEvent` v1 (contrato das convenções) e grava no Outbox.

## CQRS

| Lado | Caminho | Tecnologia |
|---|---|---|
| **Escrita** | Endpoint → `IDispatcher` → behaviors (log → validação → UoW) → `CommandHandler` → `IOrderRepository` → agregado → `UnitOfWork.SaveChanges` (despacha os eventos de domínio + Outbox, uma transação) | EF Core |
| **Leitura** | Endpoint → `IDispatcher` → behaviors (log) → `QueryHandler` → SQL direto em `order_summaries` / `order_lines` → DTO | Dapper |

- **Read model `order_summaries`:** `order_id`, `customer_id`, `status`, `total_cents`, `currency`, `line_count`, `placed_at`, `updated_at`. Índices `(customer_id, placed_at DESC, order_id)` para o keyset e `(status, placed_at)`.
- Commands retornam `Result` ou `Result<OrderId>`, nunca a entidade.
- Queries retornam DTOs `record` feitos para a API, nunca entidades.

## API (v1)

| Método | Rota | Caso de uso |
|---|---|---|
| POST | `/api/v1/orders` | `PlaceOrderCommand`. Header `Idempotency-Key`. `201` + `Location` |
| GET | `/api/v1/orders/{id}` | `GetOrderByIdQuery` |
| GET | `/api/v1/orders?customerId=&status=&cursor=&limit=` | `ListCustomerOrdersQuery` (keyset) |
| POST | `/api/v1/orders/{id}/cancel` | `CancelOrderCommand` |
| GET | `/health/live`, `/health/ready`, `/metrics` | Operação |

Mapeamento de erros: `ErrorType.Validation → 400`, `NotFound → 404`, `Conflict → 409`, `BusinessRule → 422`, sempre em Problem Details com o `code` do erro (ex.: `Order.AlreadyPaid`).

## Mensageria

- **Publica (via Outbox):** `orders.order.created`, `orders.order.paid`, `orders.order.cancelled`.
- **Consome:** `payments.payment.approved` → `ConfirmPaymentCommand`; `payments.payment.failed` → `RejectPaymentCommand`. O consumidor é uma **camada fina**: desserializa o evento de integração, monta o command e chama o `IDispatcher`. Regra de negócio no consumer é proibida.
- **Outbox:** tabela `outbox_messages` gravada na mesma transação; `BackgroundService` lê com `FOR UPDATE SKIP LOCKED`, publica com *publisher confirms* e marca como enviada.
- **Inbox:** `processed_messages (event_id PK, consumer, processed_at)`, gravada na mesma transação do command.

## Marcos

Cada item é **uma issue e um PR**, com 3 a 8 commits em média.

### M0 — Fundação (≈ 5 PRs)
1. `chore`: solução e projetos (com o SharedKernel), `Directory.Build.props`, `.editorconfig`, analyzers, README esqueleto.
2. `ci`: GitHub Actions com build, `dotnet format --verify-no-changes` e testes; branch protection.
3. `ci`: SonarCloud no PR + badge de quality gate.
4. `chore`: templates de issue e PR (**com checklist de Clean Code e DDD**), labels, milestones, `docs/CONVENCOES.md`, `docs/ROADMAP.md`.
5. `docs`: ADR 0001 (Clean Architecture + DDD + CQRS: por quê e até onde), ADR 0002 (sem MediatR: despachante próprio), ADR 0003 (CQRS sem event sourcing), `docs/GLOSSARIO.md`.

### M1 — Shared Kernel e domínio puro (≈ 6 PRs)
6. `feat(kernel)`: `Entity<TId>`, `AggregateRoot<TId>` (lista de eventos de domínio), `ValueObject`, `IDomainEvent`, `Result`/`Result<T>`/`Error` + testes.
7. `feat(domain)`: value objects `Money`, `Sku`, `Email`, `Quantity`, `CustomerId`, `PaymentId` + testes (inclusive igualdade e entradas inválidas).
8. `feat(domain)`: agregado `Order` + `OrderLine` + factory `Place` com as invariantes + testes.
9. `feat(domain)`: `ConfirmPayment` e `Cancel`, máquina de estados, eventos de domínio, `OrderErrors` + testes de todas as transições (`[Theory]`).
10. `test(arch)`: testes de arquitetura (NetArchTest) com as regras de camadas e de setters listadas acima. As de handlers entram no M2, quando houver o que verificar.
11. `refactor`: rodada de Clean Code no domínio guiada pelo SonarCloud; registre no PR o que mudou e por quê.
→ **Release v0.1.0** (domínio completo, sem banco)

### M2 — Application: despachante e CQRS (≈ 6 PRs)
12. `feat(app)`: `ICommand`/`IQuery`/handlers/`IDispatcher` + registro automático por *assembly scanning* + testes.
13. `feat(app)`: pipeline behaviors (decorators): `LoggingBehavior`, `ValidationBehavior` (FluentValidation → `Result` de validação), `UnitOfWorkBehavior` (só para commands) + testes.
14. `feat(app)`: `PlaceOrder` e `CancelOrder` (command + handler + validator) com repositório e UoW mockados (NSubstitute) + testes. Inclui o teste de arquitetura dos handlers (`sealed`, `internal` e nome).
15. `feat(app)`: queries `GetOrderById` e `ListCustomerOrders` com `ISqlConnectionFactory` (por enquanto contra um fake) + DTOs. Inclui o teste de arquitetura que impede query handler de depender de `IOrderRepository`.
16. `feat(api)`: endpoints, OpenAPI, `Result` → Problem Details, middleware de correlation ID.
17. `test(api)`: testes funcionais com `WebApplicationFactory` (status codes, validação, 404, 409, 422).

### M3 — Persistência: lado de escrita (≈ 4 PRs)
18. `feat(infra)`: `OrdersDbContext`, mapeamentos (VOs como *complex types*/conversores, IDs tipados, `OrderLine` como coleção do agregado), migrations.
19. `feat(infra)`: `OrderRepository` + `UnitOfWork` que **despacha os eventos de domínio antes do commit**, na mesma transação; concorrência otimista (`xmin`).
20. `feat`: `Idempotency-Key` no POST (tabela `idempotency_keys` com hash do body; mesma chave + body diferente → `422`).
21. `test(integration)`: Testcontainers Postgres: repositório, UoW, concorrência (duas alterações simultâneas → uma falha com `409`).

### M4 — Persistência: lado de leitura (≈ 4 PRs)
22. `feat(read)`: migration de `order_summaries` + `OrderPlaced/Paid/CancelledDomainEventHandler` atualizando o read model na mesma transação.
23. `feat(read)`: query handlers com Dapper (SQL escrito à mão, paginação keyset).
24. `perf(db)`: índices do read model; **ADR com o `EXPLAIN ANALYZE` antes e depois** (gere 1 milhão de pedidos de teste).
25. `test(integration)`: escreve pelo command → lê pela query → o read model está consistente; teste que garante que o handler de query não toca no EF.
→ **Release v0.2.0** (CQRS completo)

### M5 — Docker e entrega (≈ 3 PRs)
26. `chore`: Dockerfile multi-stage não-root, `docker-compose.yml` de desenvolvimento.
27. `ci`: job de integração, relatório de cobertura no PR, build e push da imagem para o GHCR.
28. `feat`: health checks `live`/`ready`.

### M6 — Eventos de integração (≈ 5 PRs)
29. `feat(infra)`: conexão RabbitMQ resiliente, exchange, filas e DLQs conforme as convenções.
30. `feat`: Outbox: os domain event handlers traduzem para eventos de integração v1 e gravam em `outbox_messages`; `BackgroundService` publicador.
31. `feat`: consumers finos de `payments.payment.*` → `ConfirmPayment`/`RejectPayment` commands + Inbox + retry → DLQ.
32. `test(integration)`: Testcontainers RabbitMQ. Cenários: evento publicado após o commit; **nenhum evento se a transação falha**; mesma mensagem 2x = efeito 1x; mensagem envenenada vai para a DLQ.
33. `docs`: ADR "evento de domínio vs. de integração" e "Outbox vs. transação distribuída" + diagrama de sequência (Mermaid).
→ **Release v0.3.0**

### M7 — Observabilidade (≈ 3 PRs)
34. `feat(obs)`: OpenTelemetry com traces (ASP.NET, EF, Npgsql/Dapper, spans manuais em publish/consume com `traceparent`) + `TracingBehavior` no pipeline (um span por command/query).
35. `feat(obs)`: métricas de negócio (`orders_placed_total`, `orders_paid_total`, `outbox_pending_messages`, duração por command/query) via `MetricsBehavior`.
36. `feat(obs)`: Serilog JSON com `traceId`/`correlationId`; runbook "como investigar um pedido travado".
→ **Release v1.0.0**

### M8 — Extras (escolha alguns)
- **Specification pattern** para regras de elegibilidade de cancelamento reutilizáveis.
- Mutation testing com Stryker.NET no domínio (prova que os testes pegam regras quebradas).
- Rate limiting em `POST /orders`; cache de leitura com Redis no lado de query.
- Extrair o SharedKernel para um pacote NuGet no GitHub Packages, consumido pelo payments.
- Teste de carga com k6.

## Definição de pronto (vale para cada PR)

- CI verde: build, testes, **testes de arquitetura** e SonarCloud quality gate.
- Cobertura: domínio ≥ 90%, aplicação ≥ 80%.
- Regra de negócio nova está **no domínio** (não no handler, não no endpoint).
- Termo novo do negócio adicionado ao `GLOSSARIO.md`.
- ADR quando houver decisão de arquitetura.

## Como começar a sessão do Claude Code neste repo

> "Leia `docs/ROADMAP.md` e `docs/CONVENCOES.md` (principalmente a seção 8). Vamos fazer o M0, um PR por vez: crie a issue com `gh issue create`, trabalhe numa branch com o número dela, divida o PR em commits pequenos. Respeite a linguagem ubíqua do glossário nos nomes. Eu reviso antes de cada merge. Pare a cada commit, me mostre os arquivos e a mensagem e só commite depois que eu aprovar. Push e merge são meus. Comentários no código curtos e simples, no máximo 2 a 3 linhas."
