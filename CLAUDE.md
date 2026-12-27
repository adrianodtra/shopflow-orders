# Regras deste repositório

Leia `docs/ROADMAP.md` (o plano) e `docs/CONVENCOES.md` (padrões) antes de começar.

## Commits: quem faz sou eu, à mão

- Nunca rode `git commit`, `git push`, `git merge`, `git tag`, `gh pr merge` ou `gh release create`, nem se parecer mais prático.
- Trabalhe em **um commit por vez**: faça só aquela mudança, rode build e testes, pare e espere eu responder "feito". Não adiante o próximo.
- Em cada parada, me entregue dois blocos separados para copiar:
  1. o `git add` com os arquivos daquele commit, um a um (nunca `git add .`);
  2. a mensagem sozinha, em português, em Conventional Commits, com até 72 caracteres.
- Se build ou teste falhou, avise e não entregue a mensagem.
- No último commit do PR, entregue também o `git push` e o título e a descrição do PR. Abra o PR só depois que eu disser que dei push. O merge é meu.

## Comentários no código

- No máximo 2 a 3 linhas; quase sempre uma basta. Vale para `/// <summary>` e docstring também.
- Português simples e informal, como alguém com pressa: `// skip locked pra dois workers nao pegarem a mesma msg`
- Só o motivo de algo que não é óbvio. Código óbvio fica sem comentário.
- Sem banner, sem passo a passo, sem emoji, sem descrever cada parâmetro.
- Explicação longa vai para o README ou um ADR.
