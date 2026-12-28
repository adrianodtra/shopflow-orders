# ShopFlow — Convenções e contratos compartilhados

> Copie este arquivo para `docs/CONVENCOES.md` em **todos** os repositórios do ecossistema.
> Ele é a fonte da verdade para o que os serviços combinam entre si. Se mudar aqui, mude em todos os repos.

## 1. O ecossistema

ShopFlow é uma plataforma de pedidos com pagamento, separada em microsserviços, **um repositório por serviço**:

| Repositório | Linguagem | Papel |
|---|---|---|
| `shopflow-platform` | YAML / Docker / docs | Sobe tudo junto: Compose, contratos de eventos, observabilidade, Kubernetes, testes ponta a ponta |
| `shopflow-orders` | C# .NET 10 | Pedidos: criação, ciclo de vida, consulta |
| `shopflow-payments` | C# .NET 10 | Pagamentos: processa a cobrança com idempotência e um gateway simulado |
| `shopflow-notifications` | Python 3.13 | Consome todos os eventos, monta a linha do tempo do pedido no MongoDB e envia e-mails falsos |
| `shopflow-assistant` | Python 3.13 | Assistente com LLM: tool use sobre a Orders API + RAG sobre as políticas da loja |
| `shopflow-dashboard` | React + TypeScript | Painel: pedidos, linha do tempo, chat com o assistente |
| `sql-performance-lab` | SQL + Python + .NET | Laboratório de otimização de consultas (independente do ecossistema) |

## 2. Fluxo principal

```
Cliente ──POST /orders──▶ Orders (Postgres)
                             │ OrderCreated (via Outbox)
                             ▼
                        RabbitMQ  (exchange: shopflow.events)
                   ┌─────────┼──────────────┐
                   ▼         ▼              ▼
               Payments   Notifications   (futuros)
                   │ PaymentApproved / PaymentFailed (via Outbox)
                   ▼
                RabbitMQ ──▶ Orders (AwaitingPayment → Paid | Cancelled)
                         └─▶ Notifications (linha do tempo + e-mail)
```

## 3. Contrato de mensageria

- **Broker:** RabbitMQ.
- **Exchange:** `shopflow.events`, tipo `topic`, durável.
- **Routing key:** `<serviço>.<entidade>.<evento>`, em minúsculas.
- **Fila por consumidor:** `<serviço-consumidor>.<propósito>`, por exemplo `payments.order-created`.
- **Dead letter:** cada fila tem a sua DLQ, `<fila>.dlq`, via exchange `shopflow.dlx`.
- **Retry:** se falhar, tenta de novo após 1s, 5s e 30s. Depois da terceira nova tentativa, a mensagem vai para a DLQ.
- **Entrega:** at-least-once. **Todo consumidor precisa ser idempotente** e deduplicar por `eventId`.

### Filas

| Fila | Recebe |
|---|---|
| `payments.order-created` | `orders.order.created` |
| `orders.payment-result` | `payments.payment.approved`, `payments.payment.failed` |
| `notifications.order-timeline` | `orders.order.*`, `payments.payment.*` |

- As filas, DLQs e filas de espera estão em `shopflow-platform/compose/rabbitmq/definitions.json`. Se o serviço também declarar a fila, os argumentos precisam ser iguais, senão o RabbitMQ recusa.
- **Como tentar de novo:** o consumidor publica a mensagem em `<fila>.retry.1s` (depois `.5s` e `.30s`) e confirma a original. Ela volta sozinha para a fila quando o tempo acaba.
- A mensagem que volta traz o nome da fila como routing key. Para saber qual é o evento, use o `eventType` do envelope.

### Envelope (igual para todos os eventos)

```json
{
  "eventId": "6f1c...-uuid",
  "eventType": "orders.order.created",
  "version": 1,
  "occurredAt": "2026-12-20T14:03:11.123Z",
  "correlationId": "uuid do fluxo (normalmente o orderId)",
  "producer": "shopflow-orders",
  "data": { }
}
```

- Headers AMQP: `traceparent` e `tracestate` (W3C Trace Context), para o OpenTelemetry ligar os traces entre os serviços.
- `content-type: application/json`, datas em ISO-8601 UTC, valores monetários em **centavos (inteiro)** + `currency` (`"BRL"`).

### Eventos v1

| Routing key | Produtor | `data` |
|---|---|---|
| `orders.order.created` | orders | `orderId`, `customerId`, `customerEmail`, `items[] {sku, quantity, unitPriceCents}`, `totalCents`, `currency` |
| `orders.order.paid` | orders | `orderId`, `paymentId`, `paidAt` |
| `orders.order.cancelled` | orders | `orderId`, `reason` (`payment_failed` \| `customer_request`) |
| `payments.payment.approved` | payments | `paymentId`, `orderId`, `amountCents`, `currency`, `approvedAt` |
| `payments.payment.failed` | payments | `paymentId`, `orderId`, `amountCents`, `currency`, `reason`, `failedAt` |

Os JSON Schemas oficiais ficam em `shopflow-platform/contracts/events/`, e o AsyncAPI em `shopflow-platform/contracts/asyncapi.yaml`.
**Mudança incompatível = nova `version`**, e o produtor publica as duas versões até todos os consumidores migrarem.

## 4. Portas e infraestrutura local

| Componente | Porta | Observação |
|---|---|---|
| orders | 5001 | `/swagger`, `/health/live`, `/health/ready`, `/metrics` |
| payments | 5002 | idem |
| notifications | 8001 | FastAPI: `/docs`, `/health`, `/metrics` |
| assistant | 8002 | FastAPI |
| dashboard | 5173 | Vite |
| PostgreSQL | 5432 | imagem `pgvector/pgvector:pg17`; bancos `orders_db`, `payments_db`, `assistant_db` (**um banco por serviço**) |
| MongoDB | 27017 | banco `notifications` |
| RabbitMQ | 5672 / 15672 | painel de gestão em 15672 |
| Mailpit | 1025 / 8025 | SMTP falso + interface web |
| OTel Collector | 4317 / 4318 | OTLP gRPC / HTTP |
| Prometheus | 9090 | |
| Grafana | 3000 | |
| Jaeger | 16686 | interface dos traces |

Variáveis de ambiente padrão: `OTEL_EXPORTER_OTLP_ENDPOINT`, `OTEL_SERVICE_NAME`, `RABBITMQ_URL`, `DATABASE_URL` / `ConnectionStrings__Default`, `MONGO_URL`.

## 5. Padrões que todo serviço segue

- **Health checks:** `live` (o processo está de pé) e `ready` (as dependências respondem).
- **Logs estruturados em JSON**, sempre com `traceId`, `correlationId` e `service`.
- **Erros REST no formato Problem Details (RFC 9457)**: `application/problem+json`.
- **Correlation ID:** aceita `X-Correlation-Id` na entrada, gera um se não vier, propaga para os eventos.
- **Configuração só por variável de ambiente** (12-factor). Nenhum segredo commitado; `.env.example` sempre atualizado.
- **Dockerfile multi-stage**, usuário não-root. A imagem é publicada no GHCR (`ghcr.io/<seu-usuario>/<repo>`) com a tag `sha-<commit>` e `latest` na `main`.

## 6. Fluxo de Git (vale para todos os repos)

- `main` protegida: só entra por PR, com o CI verde.
- **Uma issue → uma branch → um PR.** Branch: `feat/12-criar-pedido`, `fix/31-idempotencia`, `docs/...`, `test/...`, `chore/...`.
- **Conventional Commits:** `feat(orders): cria endpoint POST /orders`, `test(payments): cobre retry do gateway`, `fix:`, `refactor:`, `docs:`, `ci:`, `chore:`.
- Commits pequenos e com sentido: um PR típico tem de 3 a 8 commits. Nada de `update`, `ajustes` ou `wip` na `main` (use squash quando os commits da branch estiverem bagunçados).
- **Template de PR** (`.github/pull_request_template.md`): contexto, o que mudou, como testar, checklist (testes, docs, ADR se houver decisão).
- **Autorrevisão antes de cada PR:** a sessão roda `/autorrevisao` no diff, resolve os achados com o dono e põe o resultado na descrição do PR. A revisão do dono antes do merge continua valendo; o que ele achar vira comentário no diff.
- **Milestones no GitHub** = os marcos do ROADMAP de cada repo. Labels: `feat`, `bug`, `tech-debt`, `docs`, `good first issue`.
- **Releases** com tag SemVer (`v0.1.0`) ao fim de cada marco, com changelog gerado pelos commits.

### 6.1 A sessão commita, só com a aprovação do dono do repo

A sessão do Claude Code roda `git commit` **só depois que o dono aprova aquele commit**, e `git push` **só quando ele pede**. Ela **nunca** roda `git merge`, `git tag`, `gh pr merge` nem `gh release create`.

**O ciclo, um commit por vez:**
1. A sessão faz **só** a mudança daquele commit e roda build e testes.
2. Ela para e mostra o bloco abaixo.
3. Você revisa o diff e aprova, pede mudança ou recusa.
4. Com a aprovação, ela commita e registra a decisão em `docs/USO-DE-IA.md`.
5. Só então ela começa a próxima mudança. Assim o diff nunca mistura dois commits.

**O que a sessão mostra em cada parada:**

Arquivos deste commit:

```text
src/Orders.Domain/Common/Money.cs
tests/Orders.Domain.UnitTests/MoneyTests.cs
```

Mensagem:

```text
feat(domain): adiciona value object Money com validação de moeda
```

- O `git add` usa os arquivos um a um, nunca `git add .`.
- A mensagem é em português, em Conventional Commits, com até 72 caracteres no título. Corpo só quando o motivo não for óbvio, com 1 ou 2 linhas.
- Commit feito pela sessão leva a linha `Co-Authored-By` do Claude.
- Se build ou teste falhou, a sessão avisa e não pede aprovação.
- No último commit do PR, ela mostra também o título e a descrição, e pergunta se pode dar push e abrir o PR. O pedido vale só para aquele PR.
- Issues e branches a sessão pode criar sozinha. O merge e a tag da release são seus.

## 7. Documentação em cada repo

- `README.md`: o que é, diagrama, como rodar em 1 comando, como testar, decisões principais, prints (Swagger, Grafana, Jaeger).
- `docs/adr/NNNN-titulo.md`: Architecture Decision Records (formato: Contexto → Decisão → Consequências → Alternativas consideradas).
- `docs/GLOSSARIO.md` (backends): a linguagem ubíqua do bounded context (seção 8.2).
- `docs/ROADMAP.md`: o plano do repositório (o arquivo `0X-...md` correspondente desta pasta).
- `docs/USO-DE-IA.md`: como você usou Claude Code / Copilot neste repo, **onde o código gerado estava errado e como você percebeu** (teste falhando, revisão, benchmark).

### 7.1 Comentários no código

Curtos e simples, como alguém com pressa digitando. A explicação longa vai para o README ou para um ADR.

- **Máximo de 2 a 3 linhas**, e uma linha resolve na maioria das vezes. Vale também para `/// <summary>` e docstring.
- Português informal e direto: minúscula no começo, sem ponto final, sem palavra difícil.
- Só onde ajuda: o motivo de algo estranho, uma pegadinha, um limite. Código óbvio fica sem comentário.
- Sem banner (`// ===== HANDLERS =====`), sem passo a passo numerado, sem emoji, sem listar parâmetros um por um.

```csharp
// gateway as vezes cobra e cai antes de responder, a key evita cobrar 2x
request.Headers.Add("Idempotency-Key", attempt.Key);

// skip locked pra dois workers nao pegarem a mesma msg
```

```python
# evento pode chegar fora de ordem, entao vale a data dele e nao a de chegada
latest = max(self._entries, key=lambda e: e.occurred_at)
```

Evite:

```csharp
/// <summary>
/// Este método é responsável por realizar o processamento do pagamento,
/// garantindo a idempotência da operação através da utilização de uma
/// chave única, conforme descrito na documentação de arquitetura.
/// </summary>
```

## 8. Arquitetura dos backends (obrigatório em orders, payments, notifications e assistant)

Todos os backends seguem **Clean Architecture + DDD + CQRS**, escritos com **Clean Code**. Cada um desses termos resolve um problema diferente:

| | Responde a | Onde aparece |
|---|---|---|
| **Clean Architecture** | "Quem pode depender de quem?" | camadas e regra de dependência |
| **DDD estratégico** | "Onde termina cada parte do negócio?" | um serviço = um bounded context, linguagem ubíqua, context map |
| **DDD tático** | "Como modelo as regras dentro de um contexto?" | agregados, value objects, eventos de domínio, repositórios |
| **CQRS** | "Leitura e escrita precisam do mesmo modelo?" | commands pelo domínio, queries por SQL/projeção direta |
| **Clean Code** | "Esse código é fácil de ler e mudar?" | nomes, funções pequenas, analyzers, review |

### 8.1 Clean Architecture

```
Api ──▶ Application ──▶ Domain
            ▲
Infrastructure ─┘   (implementa as interfaces de Application/Domain)
```

- **Domain:** regras de negócio puras. Não referencia EF, RabbitMQ, ASP.NET, Pydantic, nada.
- **Application:** casos de uso (commands, queries, handlers), interfaces (ports) e orquestração. Não sabe *como* persiste ou publica.
- **Infrastructure:** EF Core, Dapper, Mongo, RabbitMQ, HTTP clients, Outbox; implementa os ports.
- **Api:** HTTP, DI, middlewares, mapeamento `Result` → Problem Details.
- **A regra é verificada por teste**: NetArchTest no .NET, `import-linter` no Python. Teste de arquitetura quebrando = PR bloqueado.

### 8.2 DDD estratégico

- **Cada serviço é um bounded context**: Ordering, Payments, Notifications e Customer Support (o assistente).
- **Linguagem ubíqua:** cada repo tem `docs/GLOSSARIO.md` (termo do negócio em PT → nome no código em EN → definição). O código usa **exatamente** esses nomes. Exemplo: "colocar pedido" = `PlaceOrder`, e não `CreateOrder`, `InsertOrder` e `SaveOrder` misturados.
- **Context map** em `shopflow-platform/docs/context-map.md`:
  - Ordering → Payments: *customer/supplier*, via eventos publicados (*published language* = os contratos v1);
  - Notifications: *conformist* (aceita os eventos como vêm);
  - Payments → Gateway externo: **Anti-Corruption Layer** (o vocabulário do provedor não vaza para o domínio);
  - Customer Support → Ordering: ACL sobre a API REST (*open host service*).
- **Evento de domínio ≠ evento de integração.** O agregado levanta `OrderPlaced` (interno, com tipos do domínio). A camada de aplicação traduz para o evento de integração `orders.order.created` v1 (contrato público, só tipos primitivos). **Nunca** serialize uma entidade de domínio na fila.

### 8.3 DDD tático

- **Agregado:** a raiz (`AggregateRoot`) é o único ponto de entrada. Filhos só mudam através dela. Agregados se referenciam **só por ID**. **Uma transação altera um agregado**; os outros reagem por evento.
- **Entidades** com ID fortemente tipado (`OrderId`, `PaymentId` como `readonly record struct` no C#; `NewType` / dataclass no Python).
- **Value Objects** imutáveis, com igualdade estrutural e validação na criação: `Money`, `Email`, `Sku`, `Quantity`. **Sem obsessão por primitivos**: um `decimal` ou `string` solto não atravessa o domínio.
- **Eventos de domínio** levantados pelo agregado (`RaiseDomainEvent`) e despachados ao salvar, **dentro da transação** (assim o Outbox e os read models ficam consistentes).
- **Repositórios** só para raízes de agregado, só no lado de escrita. Interface no Domain, implementação na Infrastructure. Métodos com nomes do domínio (`GetByIdAsync`, `Add`), nada de `IQueryable` vazando.
- **Domain Services** para regras que não cabem num agregado (ex.: `RefundPolicy` no payments).
- **Factories:** métodos estáticos (`Order.Place(...)`) que garantem as invariantes; construtores privados (o EF usa os privados).
- **Erros de negócio com Result pattern:** `Result` / `Result<T>` com `Error(code, message, type)` para falhas *esperadas* ("pedido já pago"). Exceções só para o inesperado. Cada contexto tem uma classe de erros (`OrderErrors.AlreadyPaid`). A Api mapeia `Error.Type` → status HTTP + Problem Details.
- **Shared Kernel** (`Entity`, `AggregateRoot`, `ValueObject`, `IDomainEvent`, `Result`, `Error`) num projeto próprio em cada serviço .NET. Copiar entre orders e payments é uma decisão consciente (ADR); extrair para um pacote NuGet no GitHub Packages fica como extra.

### 8.4 CQRS

- **Commands** mudam estado e retornam no máximo `Result` / ID. Fluxo: handler → repositório carrega o agregado → método de domínio → Unit of Work salva (com eventos e Outbox na mesma transação).
- **Queries** não mudam estado e **não passam pelo modelo de domínio nem pelos repositórios**: SQL direto e otimizado (**Dapper** no .NET; consulta direta no Python) retornando DTOs de leitura feitos para a tela ou a API.
- **Read models** quando a leitura tem formato diferente da escrita:
  - o orders mantém a tabela desnormalizada `order_summaries`, atualizada por handlers de eventos de domínio na mesma transação;
  - o notifications **inteiro** é um read model alimentado por eventos de integração.
- **Despachante próprio** (sem MediatR, ver seção 9):
  - interfaces: `ICommand<TResult>`, `IQuery<TResult>`, `ICommandHandler<,>`, `IQueryHandler<,>`, `IDispatcher`;
  - *pipeline behaviors* como decorators: logging, validação (FluentValidation), métricas, e **transação/Unit of Work só para commands**;
  - no Python: `CommandBus` / `QueryBus` com registro por tipo e middlewares.
- **Nível adotado:** CQRS "lógico" (o mesmo banco, modelos e caminhos separados), **sem event sourcing**. Registre num ADR por que não usar event sourcing (complexidade vs. benefício neste domínio).

### 8.5 Clean Code

**Regras (checadas no review):**
- nomes da linguagem ubíqua; nada de `data`, `info`, `manager`, `helper`, `utils`;
- métodos curtos, com um nível de abstração cada; **guard clauses** em vez de `if` aninhado;
- sem números mágicos; sem parâmetro `bool` que muda o comportamento (crie dois métodos);
- imutabilidade por padrão (`record`, `readonly`, `init`; `@dataclass(frozen=True)`); funções puras no domínio;
- comentário explica o **porquê**, nunca o quê, em no máximo 2 a 3 linhas simples (seção 7.1); código morto se apaga;
- um teste por comportamento, com nome que descreve a regra: `Cancel_WhenOrderIsPaid_ReturnsAlreadyPaidError`.

**Ferramentas:**
- .NET: analyzers + `TreatWarningsAsErrors` + `dotnet format`;
- Python: ruff com regras amplas (inclui complexidade `C901` e `PL`) + mypy strict;
- **SonarCloud** (gratuito para repositórios públicos) analisando cada PR: code smells, duplicação, complexidade, cobertura. Badge de *quality gate* no README.

**Template de PR:** inclui um checklist de Clean Code e de DDD ("a regra nova está no domínio?", "algum primitivo deveria virar value object?", "a query passou pelo domínio sem necessidade?").

## 9. Escolhas de bibliotecas e cuidados com licença

Algumas bibliotecas populares do .NET passaram a ter **licença comercial** em 2025. Evite-as para não criar dívida de licença, e registre isso num ADR:

| Evite | Use |
|---|---|
| MediatR (v13+) | handlers próprios em interface simples (`ICommandHandler<T>`), ou nada |
| AutoMapper (v15+) | mapeamento manual / métodos de extensão |
| MassTransit (v9+) | `RabbitMQ.Client` 7.x direto (você aprende mais) |
| FluentAssertions (v8+) | Shouldly ou AwesomeAssertions |

Verifique a licença vigente de cada pacote antes de adicionar; isso pode mudar.
