# 0002: Despachante próprio, sem MediatR

- **Status:** aceito
- **Data:** 2026-12-27

## Contexto

Com CQRS ([ADR 0001](0001-clean-architecture-ddd-cqrs.md)), cada caso de uso é um command ou uma query com seu handler. Falta uma peça que receba a mensagem, ache o handler e aplique em volta dele o que é comum a todos: log, validação, métricas e transação.

No .NET, a escolha mais conhecida para isso é o MediatR. Até a versão 12.5 ele usa a licença Apache-2.0. Da 13 em diante, a licença é dupla: RPL-1.5, que exige publicar o código do software construído com ele, ou uma licença do fornecedor.

O que precisamos é pequeno: um handler por mensagem e uma sequência fixa de comportamentos.

## Decisão

Escrever um despachante próprio na camada de Application, só com o necessário:

- `ICommand<TResult>` e `IQuery<TResult>` para as mensagens
- `ICommandHandler<,>` e `IQueryHandler<,>` para os casos de uso
- `IDispatcher` para achar o handler no container e executá-lo
- behaviors como decorators, em ordem explícita
- registro automático dos handlers ao subir a aplicação

Command e query são tipos diferentes de propósito: a transação envolve só commands, e isso fica visível no código.

### Até onde vamos

O despachante não terá envio para vários handlers, streaming nem configuração por atributo. Eventos de domínio têm um mecanismo separado. Se precisarmos de algo além disso, revemos esta decisão antes de aumentar o código.

## Consequências

**Ganhamos**

- nenhuma dependência de licença numa peça usada por todos os casos de uso
- código curto, que dá para ler e depurar inteiro
- commands e queries separados pelo tipo, não por convenção

**Pagamos**

- o código é nosso: bugs, testes e manutenção também
- quem conhece MediatR precisa aprender uma variação
- achar o handler pelo tipo da mensagem envolve reflection e generics, a parte mais delicada
- erro de registro só aparece ao executar, então um teste precisa garantir que toda mensagem tem exatamente um handler

## Alternativas consideradas

- **MediatR 13 ou mais novo:** maduro e conhecido, mas nos obrigaria a seguir a RPL-1.5 ou a depender dos termos do fornecedor.
- **MediatR 12.5 fixado:** licença livre, mas ficaríamos presos a uma versão antiga, sem garantia de correções.
- **Injetar os handlers direto nos endpoints:** o mais simples, e os decorators ainda funcionariam. Perderíamos o ponto único de entrada que os endpoints e os consumers da fila vão compartilhar.
- **Outra biblioteca de mediator:** resolveria a licença hoje, mas manteria uma dependência externa para algo que cabe em poucos arquivos.
