# Glossário do contexto Ordering

Os termos do negócio e seus nomes no código. O código usa **exatamente** estes nomes. Termo novo entra aqui no mesmo PR em que aparece no código.

## O pedido

| Negócio | Código | Definição |
|---|---|---|
| Pedido | `Order` | O que o cliente quer comprar, do momento em que é colocado até ser pago ou cancelado. É a raiz do agregado |
| Linha do pedido | `OrderLine` | Um SKU, a quantidade e o preço unitário congelado no momento do pedido. Não muda depois |
| Subtotal | `Subtotal` | Preço unitário vezes a quantidade de uma linha. Sempre calculado |
| Total | `Total` | Soma das linhas. Sempre calculado, nunca informado de fora |
| Cliente | `CustomerId` | Quem colocou o pedido. Aqui só guardamos a identificação; o cadastro não é deste serviço |
| Pagamento | `PaymentId` | Qual cobrança do Payments pagou o pedido. Aqui só guardamos a identificação, para reconhecer uma confirmação repetida |

## Valores

| Negócio | Código | Definição |
|---|---|---|
| Dinheiro | `Money` | Valor em centavos, a partir de zero, mais a moeda. Moedas diferentes não se somam |
| Moeda | `Currency` | Em que moeda está o valor. Por enquanto, só `BRL` |
| SKU | `Sku` | Código que identifica o produto, sem diferença entre maiúsculas e minúsculas. Não se repete no pedido: se vier duas vezes, as quantidades se somam |
| Quantidade | `Quantity` | Unidades de um SKU, de 1 a 100 |
| E-mail | `Email` | Endereço do cliente para os avisos sobre o pedido |

## Situação do pedido

| Negócio | Código | Definição |
|---|---|---|
| Aguardando pagamento | `OrderStatus.AwaitingPayment` | Estado inicial, assim que o pedido é colocado |
| Pago | `OrderStatus.Paid` | O pagamento foi aprovado. Estado final |
| Cancelado | `OrderStatus.Cancelled` | O pedido não segue adiante. Estado final |

```mermaid
stateDiagram-v2
    [*] --> AwaitingPayment: Place
    AwaitingPayment --> Paid: ConfirmPayment
    AwaitingPayment --> Cancelled: Cancel
```

## Ações

| Negócio | Código | Definição |
|---|---|---|
| Colocar pedido | `Order.Place`, `PlaceOrder` | O cliente confirma itens e quantidades, e o pedido nasce aguardando pagamento |
| Confirmar pagamento | `Order.ConfirmPayment`, `ConfirmPayment` | O Payments aprovou a cobrança, e o pedido fica pago |
| Recusar pagamento | `RejectPayment` | O Payments recusou a cobrança. No agregado, vira um cancelamento |
| Cancelar pedido | `Order.Cancel`, `CancelOrder` | Encerra o pedido antes de pago, a pedido do cliente ou por pagamento recusado |
| Motivo do cancelamento | `CancellationReason` | Por que foi cancelado: pedido do cliente ou pagamento recusado |

## O que aconteceu

Eventos de domínio, sempre no passado. Ficam dentro deste serviço; os que saem para a fila são os de integração, descritos nas [convenções](CONVENCOES.md).

| Negócio | Evento de domínio | Evento de integração |
|---|---|---|
| Pedido colocado | `OrderPlaced` | `orders.order.created` |
| Pedido pago | `OrderPaid` | `orders.order.paid` |
| Pedido cancelado | `OrderCancelled` | `orders.order.cancelled` |

## Nomes que evitamos

| Evite | Use | Por quê |
|---|---|---|
| `CreateOrder`, `InsertOrder`, `SaveOrder` | `PlaceOrder` | "Criar" e "salvar" falam do sistema; o cliente coloca um pedido |
| `Pending` | `AwaitingPayment` | "Pendente" não diz o que falta |
| `OrderItem` | `OrderLine` | A linha tem quantidade e preço; item se confunde com o produto |
| `Price`, `Amount` como número solto | `Money` | Sem a moeda, o valor fica ambíguo |
