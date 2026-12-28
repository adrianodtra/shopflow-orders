# 0003: CQRS sem event sourcing

- **Status:** aceito
- **Data:** 2026-12-27

## Contexto

CQRS e event sourcing aparecem juntos com frequência, mas são decisões separadas. CQRS separa o modelo de escrita do de leitura. Event sourcing troca o que é gravado: em vez do estado atual, a sequência de eventos que levou a ele.

O [ADR 0001](0001-clean-architecture-ddd-cqrs.md) adotou CQRS e eventos de domínio. Falta decidir se esses eventos serão a fonte da verdade do pedido.

O pedido tem três estados e duas transições: de aguardando pagamento para pago ou para cancelado. As linhas não mudam depois que ele é colocado.

## Decisão

Gravar o **estado atual** do pedido em tabelas relacionais. Os eventos de domínio existem, mas só avisam o resto do sistema do que acabou de acontecer.

- A escrita e a leitura usam o mesmo Postgres, com modelos separados.
- O read model `order_summaries` é atualizado pelos handlers de eventos de domínio, **na mesma transação** da escrita.
- Os eventos de domínio não são guardados como histórico. O que vai para o Outbox é o evento de integração, e só para ser publicado.

## Consequências

**Ganhamos**

- quem grava um pedido já o encontra na listagem, sem atraso entre escrita e leitura
- SQL, migrations e backup comuns, sem ferramenta especial
- mudar um evento de domínio não exige converter eventos antigos

**Pagamos**

- não dá para reconstruir o pedido como estava em um momento qualquer, só ver as datas guardadas nele
- um read model novo é preenchido a partir das tabelas, não reprocessando eventos
- atualizar o read model deixa cada escrita um pouco mais lenta
- leitura e escrita dividem o mesmo banco, então não escalam separadamente

A linha do tempo do pedido, que seria o uso mais natural do histórico, fica no serviço de notifications, montada com os eventos de integração.

## Alternativas consideradas

- **Event sourcing:** daria auditoria completa e reconstrução do estado. Em troca, traria versionamento de eventos, snapshots e projeções. É muito para um ciclo de vida com duas transições.
- **Read model atualizado por fila:** a escrita ficaria mais leve, mas o cliente poderia criar um pedido e não vê-lo na lista logo depois.
- **Sem read model, com consultas direto nas tabelas de escrita:** mais simples e suficiente com pouco volume. A listagem, porém, dependeria de joins e somas a cada consulta, e o modelo de escrita ficaria preso ao formato das telas.
- **Tabela de histórico só para auditoria:** pode ser somada depois sem mudar esta decisão, se surgir a necessidade.

## Quando rever

- se o negócio exigir auditoria de cada mudança ou consulta ao passado
- se o ciclo de vida crescer, com devolução parcial ou edição do pedido, por exemplo
- se a leitura precisar escalar separada da escrita
