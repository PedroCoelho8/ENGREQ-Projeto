# Requisitos Funcionais e Casos de Uso para a Aplicação AMAP

## Requisitos Funcionais

### 1. **Gestão de Subscrições**

- **Formulários de Encomenda**:

  - Os consumidores podem fazer encomendas quinzenais ou trimestrais.
  - O formulário deve permitir selecionar múltiplos produtos de diferentes produtores e indicar quantidades (em kg ou unidades).
  - O consumidor pode visualizar o portfólio de cada produtor com descrição, foto, e preço dos produtos.
  - O produtor deve poder atualizar a disponibilidade dos produtos e preços a cada trimestre.

- **Subscrição Flexível**:

  - Os consumidores podem ajustar as suas encomendas antes do início de cada período (quinzenal ou trimestral).
  - Os consumidores podem salvar as encomendas como rascunhos e editá-las posteriormente.

- **Relatórios Personalizados**:

  - Os consumidores recebem relatórios detalhados sobre suas encomendas, com a opção de alterar ou cancelar produtos.

- **Limite de Produtos**:
  - O produtor pode definir limites de quantidade para cada produto.

### 2. **Gestão de Produtos e Oferta**

- **Catálogo de Produtos**:

  - Os produtores podem inserir e atualizar produtos no sistema, incluindo fotos, descrições, preços e quantidades disponíveis.
  - O sistema deve agrupar os produtos por tipo (ex: hortícolas, frutas, laticínios) para facilitar a visualização.
  - O produtor pode adicionar ou remover produtos antes do início de cada período, conforme necessidade.

- **Comunicação de Disponibilidade**:

  - O sistema notifica os consumidores quando novos produtos estão disponíveis ou quando há escassez de um produto já pedido.

- **Upload de Certificados**:
  - O produtor pode fazer upload de certificados (como o de agricultura biológica), para que os consumidores tenham acesso a essa informação.

### 3. **Gestão de Encomendas e Entregas**

- **Notificação de Entregas**:

  - O sistema envia notificações automáticas para os consumidores sobre a data das entregas e os produtos que foram encomendados.
  - O sistema deve permitir que os consumidores possam receber notificações de qualquer alteração nas entregas (adiamento, cancelamento, alteração de produto).

- **Relatórios de Encomendas**:
  - O produtor pode gerar relatórios detalhados sobre as encomendas feitas pelos consumidores, com as quantidades de cada produto e o valor total por consumidor.
  - O sistema deve permitir a exportação desses relatórios em formatos como Excel ou PDF.

### 4. **Gestão de Pagamentos**

- **Pagamentos Coletivos**:

  - O sistema pode consolidar os pagamentos dos consumidores em um único pagamento para a AMAP, dividindo automaticamente entre os produtores, evitando múltiplos pagamentos individuais.
  - O sistema deve oferecer várias opções de pagamento, incluindo pagamentos antecipados ou mensais.

- **Gestão de Pagamentos e Faturas**:
  - O produtor pode emitir faturas para os consumidores.
  - A plataforma deve manter um histórico de pagamentos e faturas para consulta posterior.

### 5. **Gestão de Inscrições e Cancelamentos**

- **Cancelamento de Entregas**:

  - O produtor pode cancelar uma entrega com aviso prévio, e o sistema deve comunicar isso aos consumidores.
  - Se houver pagamento antecipado, o sistema deve gerar uma lógica para reembolsos ou ajustes nas próximas entregas.

- **Gestão de Cancelamentos de Subscrição**:
  - O sistema deve permitir que os consumidores cancelem a sua subscrição, com a opção de justificar a desistência através de um inquérito.

### 6. **Relatórios e Análises**

- **Relatório de Produção**:

  - O produtor tem acesso a um relatório com informações detalhadas sobre a quantidade e tipos de produtos solicitados pelos consumidores, agrupados por data de entrega.

- **Análise de Escassez de Produtos**:
  - O sistema deve notificar os consumidores sobre escassez de produtos específicos, permitindo que o produtor decida sobre o racionamento ou alteração das encomendas.

---

## Casos de Uso

### 1. **Caso de Uso: Submissão de Encomenda pelo Consumidor**

- **Ator**: Consumidor
- **Fluxo Principal**:
  1.  O consumidor acessa o formulário de encomenda da AMAP.
  2.  O consumidor seleciona os produtos que deseja adquirir, com a possibilidade de ajustar a quantidade (em kg ou unidades).
  3.  O consumidor visualiza detalhes sobre cada produto (foto, descrição, preço).
  4.  O consumidor finaliza a encomenda e submete o formulário.
  5.  O sistema confirma a submissão da encomenda e envia um resumo para o consumidor.
- **Fluxo Alternativo**:
  - Se o produto não está disponível, o sistema informa o consumidor e permite que ele altere ou remova o item da sua encomenda.

### 2. **Caso de Uso: Alteração de Produtos pelo Produtor**

- **Ator**: Produtor
- **Fluxo Principal**:
  1.  O produtor acessa o sistema para atualizar a sua oferta de produtos para o próximo período.
  2.  O produtor altera a quantidade, preço e descrição dos produtos.
  3.  O produtor adiciona ou remove produtos da sua oferta.
  4.  O sistema salva as alterações e envia notificações aos consumidores sobre as atualizações.
- **Fluxo Alternativo**:
  - Se o produtor exceder o limite de produtos para determinado item, o sistema avisa sobre a necessidade de ajuste.

### 3. **Caso de Uso: Notificação de Entregas**

- **Ator**: Consumidor
- **Fluxo Principal**:
  1.  O sistema envia uma notificação para o consumidor 24 horas antes da entrega informando a data e os produtos que serão entregues.
  2.  O consumidor confirma a entrega e verifica os produtos na sua encomenda.
- **Fluxo Alternativo**:
  - Se o consumidor tiver alterações a fazer (ex: adicionar ou remover produtos), o sistema permite que ele modifique a encomenda até o prazo estabelecido.

### 4. **Caso de Uso: Pagamento Consolidado**

- **Ator**: Consumidor
- **Fluxo Principal**:
  1.  O consumidor realiza um pagamento único para todas as encomendas da AMAP, com a divisão do valor entre os vários produtores.
  2.  O sistema gera um recibo de pagamento e envia uma confirmação para o consumidor.
  3.  O produtor recebe a sua parte do pagamento, conforme os valores estabelecidos.
- **Fluxo Alternativo**:
  - O sistema oferece a possibilidade de pagamento mensal ou adiantado, dependendo do acordo entre o consumidor e a AMAP.

### 5. **Caso de Uso: Gestão de Incumprimento de Entrega**

- **Ator**: Produtor
- **Fluxo Principal**:
  1.  O produtor identifica que não poderá cumprir a entrega de um determinado produto.
  2.  O produtor comunica o incumprimento aos consumidores através do sistema.
  3.  O sistema notifica os consumidores e oferece alternativas (ex: reembolso ou alteração de encomenda).
- **Fluxo Alternativo**:
  - Se o pagamento já foi efetuado, o sistema sugere a criação de um crédito ou reembolso proporcional.

### 6. **Caso de Uso: Cancelamento de Subscrição**

- **Ator**: Consumidor
- **Fluxo Principal**:
  1.  O consumidor acessa a sua conta na AMAP e opta por cancelar a subscrição.
  2.  O sistema pede um motivo para o cancelamento (inquérito de saída).
  3.  O sistema atualiza o status da subscrição e envia uma confirmação de cancelamento.
- **Fluxo Alternativo**:
  - O consumidor pode optar por "pausar" a subscrição, com a possibilidade de retomá-la no futuro.
