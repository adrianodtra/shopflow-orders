---
name: autorrevisao
description: Autorrevisão do diff da branch contra a main, com o checklist do template de PR. Use antes de abrir cada PR neste repositório, ou quando o dono pedir para revisar o diff.
---

# Autorrevisão do diff

Leia o diff como quem não escreveu o código e quer achar problema. Não commite, não faça push e não comente no GitHub durante a revisão.

## 1. Rode o script

```bash
bash .claude/skills/autorrevisao/checar.sh
```

Compara a branch com `origin/main`. `FALHA` precisa ser resolvida. `OLHAR` é suspeita: confira e diga por que está certo ou errado.

## 2. Leia o diff inteiro

```bash
git diff origin/main...HEAD
```

Abra também os arquivos em volta quando o diff não bastar. Procure, nesta ordem:

1. **Erro de comportamento:** caso de borda, nulo, transição de estado errada, idempotência, concorrência, transação.
2. **Teste que não prova nada:** passaria mesmo com a regra quebrada? Na dúvida, quebre a regra numa cópia fora do repo e veja se o teste falha.
3. **DDD e CQRS:** regra fora do domínio, primitivo solto, agregado alterado sem passar pela raiz, query passando pelo domínio, nome diferente do glossário.
4. **Contrato:** evento, rota ou erro diferente de `docs/CONVENCOES.md`.
5. **Clean Code:** nome vago, método longo, número mágico, `bool` que muda o comportamento, código morto, comentário que repete o código.
6. **Escopo:** mudança que não pertence à issue.
7. **Docs:** README, glossário, roadmap ou ADR que ficou desatualizado.

## 3. Percorra o checklist

Passe por cada item de `.github/pull_request_template.md` e marque só com evidência: um arquivo, um teste ou a saída de um comando. O que não se aplica recebe "n/a" com o motivo. O que não deu para verificar fica desmarcado, e isso é dito.

## 4. Resolva os achados

Cada correção é um commit e segue a regra do `CLAUDE.md`: mostrar, esperar a aprovação e só então commitar. Depois de corrigir, rode de novo do passo 1.

Marque o item da autorrevisão só quando não houver achado em aberto. Achado que o dono decidiu aceitar entra na seção como "aceito", com o motivo.

## 5. Escreva o resultado na descrição do PR

```markdown
## Autorrevisão

Feita pela IA com `/autorrevisao` no commit `<hash>`.

- **Achados:** <o que foi achado e como foi resolvido, ou "nenhum">
- **Não verificado:** <o que ficou de fora, ou "nada">
```

Achado de verdade também vai para "Erros da IA" em `docs/USO-DE-IA.md`. Não invente achado para a seção parecer útil. A revisão do dono antes do merge continua necessária.
