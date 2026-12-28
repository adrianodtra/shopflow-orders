# Regras deste repositório

Leia `docs/ROADMAP.md` (o plano) e `docs/CONVENCOES.md` (padrões) antes de começar.

## Commits: você faz, só depois da minha aprovação

- Rode `git commit` só depois que eu aprovar aquele commit. A aprovação vale só para ele.
- Rode `git push` e abra o PR só quando eu pedir. O pedido vale só para aquele PR.
- Nunca rode `git merge`, `git tag`, `gh pr merge` ou `gh release create`, nem se parecer mais prático.
- Trabalhe em **um commit por vez**: faça só aquela mudança, rode build e testes, pare e espere eu aprovar. Não adiante o próximo.
- Em cada parada, me mostre:
  1. os arquivos daquele commit, um a um (nunca use `git add .`);
  2. a mensagem, em português, em Conventional Commits, com até 72 caracteres no título.
- Se build ou teste falhou, avise e não peça aprovação.
- Registre em `docs/USO-DE-IA.md` o que eu aprovei, alterei ou recusei, com o motivo, e os erros da IA.
- Antes de cada PR, rode `/autorrevisao` no diff, resolva os achados comigo e só então marque o item no checklist.
- No último commit do PR, me mostre também o título e a descrição, e pergunte se pode dar push e abrir o PR. O merge é meu.

## Comentários no código

- No máximo 2 a 3 linhas; quase sempre uma basta. Vale para `/// <summary>` e docstring também.
- Português simples e informal, como alguém com pressa: `// skip locked pra dois workers nao pegarem a mesma msg`
- Só o motivo de algo que não é óbvio. Código óbvio fica sem comentário.
- Sem banner, sem passo a passo, sem emoji, sem descrever cada parâmetro.
- Explicação longa vai para o README ou um ADR.
