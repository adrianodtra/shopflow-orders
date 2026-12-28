## Contexto

<!-- por que essa mudança existe -->

Closes #

## O que mudou

-

## Como testar

-

## Checklist

- [ ] Build, testes e `dotnet format` passam
- [ ] Regra ou comportamento novo tem teste
- [ ] README e docs atualizados, se mudou algo que eles descrevem
- [ ] ADR, se houve decisão de arquitetura
- [ ] `docs/USO-DE-IA.md` atualizado
- [ ] `/autorrevisao` rodada no diff, sem achado em aberto

### DDD e CQRS

- [ ] Regra de negócio está no domínio, não no handler nem no endpoint
- [ ] Nenhum primitivo solto que deveria ser value object
- [ ] Agregado só muda pela raiz, e cada transação altera um só
- [ ] Query não passa pelo domínio nem pelo repositório
- [ ] Termo novo do negócio está no glossário e o código usa o mesmo nome

### Clean Code

- [ ] Nomes dizem a intenção, sem `data`, `info`, `helper`, `manager` ou `utils`
- [ ] Métodos curtos, com guard clauses no lugar de `if` aninhado
- [ ] Sem número mágico nem parâmetro `bool` que muda o comportamento
- [ ] Comentário só explica o porquê, e não sobrou código morto

<!-- item que não se aplica: marque e escreva "n/a" -->
