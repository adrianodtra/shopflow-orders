# 0001: Clean Architecture, DDD e CQRS

- **Status:** aceito
- **Data:** 2026-12-27

## Contexto

O shopflow-orders cuida do ciclo de vida do pedido. As regras são poucas, mas importam: transições de estado, total calculado e idempotência na confirmação do pagamento. Em volta delas há bastante infraestrutura: Postgres, RabbitMQ, Outbox e telemetria.

A leitura e a escrita também pedem coisas diferentes. Escrever exige um pedido consistente. Ler exige listas rápidas e paginadas, que não precisam das regras.

Este é ainda o serviço de referência do ShopFlow: os outros backends seguem o mesmo desenho, então ele precisa ser explícito e verificável.

## Decisão

Usar os três juntos, cada um para um problema:

- **Clean Architecture** define quem depende de quem. O domínio não conhece banco, fila nem HTTP. Testes de arquitetura vão verificar essa regra.
- **DDD tático** define como as regras são modeladas. O agregado `Order` é o único ponto de entrada para mudar um pedido, e os value objects impedem valores inválidos.
- **CQRS** separa os caminhos. Commands passam pelo domínio com EF Core. Queries leem direto com Dapper, sem passar pelo domínio nem pelos repositórios.

### Até onde vamos

| Usamos | Não usamos |
|---|---|
| um agregado, `Order` | agregados extras sem uma regra que peça |
| um banco, com modelos de leitura e escrita separados | bancos separados para leitura e escrita |
| read model atualizado na mesma transação | event sourcing ([ADR 0003](0003-cqrs-sem-event-sourcing.md)) |
| despachante próprio e simples ([ADR 0002](0002-despachante-proprio-sem-mediatr.md)) | biblioteca de mediator |
| interface onde há algo externo a isolar | interface para toda classe |

## Consequências

**Ganhamos**

- regras testáveis sem banco, fila ou servidor
- consultas otimizadas sem deformar o domínio
- troca de infraestrutura sem mexer nas regras
- um desenho que os outros serviços podem repetir

**Pagamos**

- mais projetos, arquivos e mapeamentos do que um CRUD teria
- mais tempo para quem chega entender onde cada coisa fica
- dois caminhos de acesso a dados para manter, EF Core e Dapper
- escrita um pouco mais cara, porque atualiza também o read model

Para um serviço deste tamanho, isolado, esse custo seria difícil de justificar. Aceitamos porque ele serve de referência e porque demonstrar esse desenho é um objetivo do projeto.

## Alternativas consideradas

- **CRUD em camadas, com as regras em services:** mais rápido de começar, mas as regras se espalham e qualquer service pode deixar o pedido inválido.
- **Vertical slices, sem camadas:** menos cerimônia e boa coesão por caso de uso. A proteção do domínio, porém, dependeria mais de disciplina do que da estrutura dos projetos. Aproveitamos parte da ideia: a Application é organizada por caso de uso.
- **Clean Architecture e DDD sem CQRS:** um modelo só, mas as listagens carregariam agregados inteiros para mostrar poucos campos.
