# Uso de IA neste repositório

Registro do que a IA (Claude Code) propôs ou fez aqui e do que o dono do repo decidiu.
Só entra decisão que aconteceu de verdade. Sugestão sem resposta fica como pendente.

| Status | Significado |
|---|---|
| Aprovado | aceito como a IA propôs |
| Alterado | aceito com mudança, ou regra mudada pelo dono |
| Recusado | proposto e não aceito (com o motivo) |
| Pendente | proposto, ainda sem decisão |

## Decisões

| # | Data | Proposta ou ação da IA | Status | Decisão e motivo | Evidência |
|---|---|---|---|---|---|
| 1 | 2026-12-27 | Tornar o repo público, por causa da branch protection e do SonarCloud | Aprovado | Autorizado pelo dono | repo público |
| 2 | 2026-12-27 | `.gitignore`, `.editorconfig` e `global.json` | Aprovado | Commit autorizado pelo dono | `51f2e9e` |
| 3 | 2026-12-27 | Entregar o commit pronto para o dono fazer à mão (convenções, seção 6.1) | Alterado | O dono autorizou a IA a fazer o commit e pediu este registro | `51f2e9e` |
| 4 | 2026-12-27 | Incluir `Email` no evento `OrderPlaced`, porque o contrato exige `customerEmail` | Aprovado | Aceito como proposto | `4dc1197` |
| 5 | 2026-12-27 | Guardar o `PaymentId` em `Order`, para a idempotência de `ConfirmPayment` | Aprovado | Aceito como proposto | `4dc1197` |
| 6 | 2026-12-27 | Usar `AwaitingPayment` no lugar de `Pending` nas convenções | Aprovado | Decidido junto com o glossário; vale para todos os repos | `docs/GLOSSARIO.md` |
| 7 | 2026-12-27 | Definir o que fazer se o pagamento for aprovado depois do cancelamento | Pendente | Decidir até o M6, junto com o payments | |
| 8 | 2026-12-27 | Criar este registro em `docs/USO-DE-IA.md` | Aprovado | Pedido pelo dono, aceito como proposto | `344d48c` |
| 9 | 2026-12-27 | A IA commita sempre, mas só depois da aprovação de cada commit | Aprovado | O dono escolheu essa opção; push, merge e tag continuam dele | `70a7651` |
| 10 | 2026-12-27 | `Directory.Build.props` com analyzers recomendados e qualquer aviso quebrando o build | Aprovado | Aceito como proposto | `84b9695` |
| 11 | 2026-12-27 | Solução com 5 projetos em `src/` e as referências da regra de dependência | Aprovado | Aceito como proposto | `425c6bf` |
| 12 | 2026-12-27 | 5 projetos de teste com xUnit v3, versões de pacote centralizadas e `nuget.config` no repo | Aprovado | Aceito como proposto, inclusive ignorar projeto sem teste por enquanto | `40b7949` |
| 13 | 2026-12-27 | README inicial, com link para este registro | Aprovado | Aceito como proposto | `626311c` |
| 14 | 2026-12-27 | Deixar o `git push` com o dono, como diz a regra | Alterado | O dono autorizou a IA a fazer o push deste PR; a regra não mudou e o merge foi do dono | PR #2 |
| 15 | 2026-12-27 | Workflow do GitHub Actions com format, build e testes | Aprovado | Aceito como proposto | `93f3392` |
| 16 | 2026-12-27 | Badge do CI no README, com push e abertura do PR pela IA | Aprovado | O dono escolheu a opção com push, só para este PR | `9e543c6` |
| 17 | 2026-12-27 | Auto-fix do app no PR do CI, para avisar de falhas | Aprovado | A IA avisa e prepara a correção; commit e push seguem pedindo aprovação | PR #4 |
| 18 | 2026-12-27 | Proteger a `main`: só por PR, com o check `build` verde e sem force push | Aprovado | Aceito como proposto | regra `protege main` no GitHub |
| 19 | 2026-12-27 | Fazer os templates antes do SonarCloud | Aprovado | O dono escolheu essa ordem; o SonarCloud depende da conta e do token dele | issue #5 |
| 20 | 2026-12-27 | Template de PR com checklist geral, de DDD e de Clean Code | Aprovado | Aceito como proposto | `bf292fa` |
| 21 | 2026-12-27 | Templates de issue, labels e milestones, com push e abertura do PR pela IA | Aprovado | O dono escolheu fazer tudo, só para este PR | `38eb4f8` |
| 22 | 2026-12-27 | Fazer os ADRs e o glossário antes do SonarCloud | Aprovado | O dono escolheu essa ordem | issue #7 |
| 23 | 2026-12-27 | ADR 0001: Clean Architecture, DDD e CQRS, com custos e limites | Aprovado | Aceito como proposto | `bf01de5` |
| 24 | 2026-12-27 | ADR 0002: despachante próprio no lugar do MediatR | Aprovado | Aceito como proposto | `f442edd` |
| 25 | 2026-12-27 | ADR 0003: CQRS sem event sourcing | Aprovado | Aceito como proposto | `68e6d30` |
| 26 | 2026-12-27 | Glossário do contexto Ordering, com nomes a evitar | Aprovado | Aceito como proposto | `048f50c` |
| 27 | 2026-12-27 | Push e abertura do PR dos ADRs pela IA | Aprovado | O dono escolheu a opção com push, só para este PR | PR #8 |
| 28 | 2026-12-27 | Começar o M1 antes do SonarCloud | Aprovado | O dono escolheu essa ordem; o SonarCloud precisa estar pronto até o fim do M1 | issue #9 |
| 29 | 2026-12-27 | `Result` e `Error`, com conversão automática e Shouldly nos testes | Aprovado | Aceito como proposto | `fb200e6` |
| 30 | 2026-12-27 | `ValueObject` como `record` abstrato, no lugar da classe com lista de componentes | Aprovado | Aceito como proposto | `14d4c96` |
| 31 | 2026-12-27 | `Entity` com igualdade por tipo e id, recusando id vazio | Aprovado | Aceito como proposto | `8c00e2d` |
| 32 | 2026-12-27 | Não criar o `StronglyTypedId` previsto no roadmap | Aprovado | Os ids serão `readonly record struct`, como nas convenções | `8c00e2d` |
| 33 | 2026-12-27 | `AggregateRoot` e `IDomainEvent`, com push e abertura do PR pela IA | Aprovado | O dono escolheu a opção com push, só para este PR | `e6604bd` |
| 34 | 2026-12-27 | Deixar a autorrevisão do diff só com o dono | Alterado | O dono pediu que a IA rode uma autorrevisão antes de cada PR e marque o checklist | issue #11 |
| 35 | 2026-12-27 | Comando `/autorrevisao`, com script e roteiro, e push com abertura do PR pela IA | Aprovado | Push só se a autorrevisão não tiver achados; vale só para este PR | `6cc8710` |
| 36 | 2026-12-27 | Regras dos value objects que o roadmap não definia: `Money` sem negativo e só `BRL`, formato de `Sku` e `Email`, ids não vazios | Aprovado | Aceitas como propostas | issue #13 |
| 37 | 2026-12-27 | `Money` e `Currency`, com erro também para soma grande demais | Aprovado | Aceito como proposto | `cfa0dc3` |
| 38 | 2026-12-27 | `Quantity` com o limite de 100 valendo também para a soma, e `Money.MultiplyBy` | Aprovado | Aceito como proposto | `af015ae` |
| 39 | 2026-12-27 | `Sku` em maiúsculas, recusando espaço em volta em vez de remover | Aprovado | Aceito como proposto | `12e667d` |
| 40 | 2026-12-27 | `Email` com validação simples, recusando também caractere de controle | Aprovado | Aceito como proposto | `a9a8e2a` |
| 41 | 2026-12-27 | `CustomerId` e `PaymentId` como `struct`, e push com abertura do PR pela IA | Aprovado | Push só se a autorrevisão não tiver achados; vale só para este PR | `51019b0` |
| 42 | 2026-12-27 | Regras do `Order` em aberto no roadmap: `TimeProvider` como relógio, recusar SKU repetido com preços diferentes e `PlacedAt` no evento | Aprovado | Aceitas como propostas | issue #15 |
| 43 | 2026-12-27 | `OrderLine` imutável, com subtotal calculado e junção de linhas do mesmo SKU | Aprovado | Aceito como proposto | `019a505` |
| 44 | 2026-12-27 | `Order.Place` com as invariantes e o evento `OrderPlaced`, e push com abertura do PR pela IA | Aprovado | Push só se a autorrevisão não tiver achados; vale só para este PR | `7e485f9` |
| 45 | 2026-12-27 | Definir de onde vem o preço do item, já que o serviço não tem catálogo e aceita o de quem chama | Pendente | Decidir até o M2 | |
| 46 | 2026-12-27 | Regras de pagar e cancelar: erros `AlreadyPaid` e `AlreadyCancelled` no lugar de `InvalidTransition`, e repetir a mesma ação é sucesso | Aprovado | Aceitas como propostas; resolve a contradição entre roadmap e convenções | issue #17 |
| 47 | 2026-12-27 | `ConfirmPayment` com o evento `OrderPaid`; a recusa de pedido cancelado fica para o commit do `Cancel` | Aprovado | Aceito como proposto | `3b6dce5` |
| 48 | 2026-12-27 | `Cancel` com motivo e o evento `OrderCancelled`, e push com abertura do PR pela IA | Aprovado | Push só se a autorrevisão não tiver achados; vale só para este PR | `a1024e7` |
| 49 | 2026-12-27 | Testes de arquitetura em duas partes: camadas e setters agora, regras de handlers no M2, mais a regra do Shared Kernel | Aprovado | Aceito como proposto; teste sobre handlers que não existem não provaria nada | issue #19 |
| 50 | 2026-12-27 | Testes de camadas e de setters com `NetArchTest.Rules`, e push com abertura do PR pela IA | Aprovado | Push só se a autorrevisão não tiver achados; vale só para este PR | `088709e` |
| 51 | 2026-12-28 | Convenções iguais às do platform (`currency`, filas, retry) e push da IA só a pedido, com push e abertura do PR pela IA | Aprovado | Push só se a autorrevisão não tiver achados; vale só para este PR | `89e6827` |
| 52 | 2026-12-28 | Fazer a análise do SonarCloud pelo CI, e não pela automática, para medir a cobertura | Aprovado | O dono criou a conta e salvou o token direto no GitHub | issue #22 |
| 53 | 2026-12-28 | Job `sonar` no CI com cobertura pelo Coverlet, e push com abertura do PR pela IA | Aprovado | Push só se a autorrevisão não tiver achados; vale só para este PR | `1f1983a` |
| 54 | 2026-12-28 | Corrigir os 6 avisos do SonarCloud no `checar.sh` e aceitar o do operador `==` da `Entity`, com o motivo no código | Aprovado | Aceito como proposto; duas entidades com o mesmo id são a mesma, e o `==` segue essa regra | issue #25 |
| 55 | 2026-12-28 | Usar `[[` no `checar.sh`, sem mudar o comportamento | Aprovado | Aceito como proposto | `f1b4fa9` |
| 56 | 2026-12-28 | Motivo do operador `==` no `Entity.cs`, e push com abertura do PR pela IA | Aprovado | Push só se a autorrevisão não tiver achados; vale só para este PR | commit `refactor(kernel): registra por que a Entity mantém o ==` |

## Erros da IA e como foram percebidos

| Data | O que estava errado | Como foi percebido | Correção |
|---|---|---|---|
| 2026-12-27 | As regras de nome do `.editorconfig` não geravam aviso no build | Teste da própria IA com código errado de propósito | `IDE1006` ligado como `warning`, antes do commit `51f2e9e` |
| 2026-12-27 | Os projetos de teste foram montados para o modo antigo (VSTest), que o xUnit v3 atual não aceita mais | `dotnet test` falhou na primeira execução | Microsoft.Testing.Platform ligado no `global.json` e dois pacotes removidos, antes do commit |
