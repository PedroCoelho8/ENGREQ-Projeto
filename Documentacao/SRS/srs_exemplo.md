# Especificação de Requisitos de Software (SRS)
## Aplicação de Subscrição AMAP/CSA

---

### 1. Introdução

#### 1.1 Objetivo
O objetivo deste documento é descrever os requisitos de software para a Aplicação de Subscrição AMAP/CSA. A aplicação conecta quintas locais a consumidores, permitindo que os clientes subscrevam entregas regulares de produtos sazonais das quintas. O sistema irá gerir as subscrições dos clientes, rastrear entregas e lidar com pagamentos para as quintas participantes no modelo de Agricultura Apoiada pela Comunidade (CSA).

#### 1.2 Âmbito
Este software irá fornecer uma plataforma web e móvel onde as quintas podem oferecer planos de subscrição aos consumidores. Os utilizadores (clientes) poderão inscrever-se para entregas regulares de produtos agrícolas, gerir as suas subscrições e acompanhar os horários de entrega. As quintas poderão gerir as subscrições dos clientes, listar os seus produtos sazonais e gerir pagamentos. A aplicação suportará notificações e mecanismos de feedback para aumentar o envolvimento dos clientes.

#### 1.3 Definições, Acrónimos e Abreviaturas
- **AMAP**: Associação para a Manutenção da Agricultura Camponesa (tradução livre de "Association pour le Maintien d'une Agriculture Paysanne").
- **CSA**: Agricultura Apoiada pela Comunidade (Community-Supported Agriculture).
- **Admin**: Administrador do sistema, responsável por gerir a aplicação.
- **Quinta**: Uma quinta registada que oferece planos de subscrição de produtos.
- **Utilizador/Cliente**: Uma pessoa que subscreve produtos das quintas.
- **Subscrição**: Um plano recorrente em que os utilizadores pagam por produtos agrícolas que recebem regularmente.

#### 1.4 Referências
- IEEE 830: IEEE Recommended Practice for Software Requirements Specifications.
- [Link para a documentação de integração com o gateway de pagamento] (se aplicável).

#### 1.5 Visão Geral
Este documento detalha a descrição geral da aplicação, os requisitos funcionais e não funcionais, interfaces de utilizador, interfaces externas e critérios de desempenho da Aplicação de Subscrição AMAP/CSA. A Secção 2 aborda a descrição de alto nível do sistema, enquanto a Secção 3 especifica os requisitos funcionais e não funcionais detalhados.

---

### 2. Descrição Geral

#### 2.1 Perspetiva do Produto
A Aplicação de Subscrição AMAP/CSA é uma plataforma web e móvel projetada para permitir que quintas locais gerem a sua base de clientes e que os consumidores subscrevam para receber produtos agrícolas frescos. A aplicação facilitará a comunicação entre quintas e utilizadores, automatizando a gestão de subscrições e processando pagamentos.

#### 2.2 Funcionalidades do Produto
- **Gestão de Perfil da Quinta**: As quintas podem criar e gerir os seus perfis, adicionar descrições da quinta e listar os planos de subscrição disponíveis.
- **Gestão de Subscrições**: Os utilizadores podem navegar pelos planos de subscrição disponíveis, inscrever-se para entregas e gerir as suas contas.
- **Rastreamento de Entregas**: Os utilizadores e as quintas podem acompanhar os horários de entrega dos produtos e atualizações.
- **Integração de Pagamento**: Suporte para pagamentos online de subscrições.
- **Sistema de Notificações**: Alertas para entregas próximas, pagamentos e solicitações de feedback.
- **Mecanismo de Feedback**: Os utilizadores podem fornecer feedback sobre as entregas e a qualidade dos produtos.

#### 2.3 Características dos Utilizadores
- **Quinta**: Utilizadores com conhecimento básico de aplicações web que gerem subscrições, listagens de produtos e entregas.
- **Cliente**: Utilizadores finais (consumidores) familiarizados com e-commerce e navegação em aplicações web/móveis para gerir subscrições e pagamentos.

#### 2.4 Restrições
- O sistema deve suportar até 1.000 utilizadores simultâneos.
- A base de dados deve armazenar pelo menos 100.000 registos relacionados com quintas, utilizadores, subscrições e transações.
- O sistema deve suportar vários idiomas (inicialmente em inglês e francês).

---

### 3. Requisitos Específicos

#### 3.1 Requisitos Funcionais

##### 3.1.1 Registo da Quinta & Gestão de Perfil
- **Descrição**: As quintas podem registar-se e gerir os seus perfis, incluindo descrições da quinta, imagens e planos de subscrição disponíveis.
- **Entrada**: Nome da quinta, descrição, detalhes da subscrição (tipo, frequência, preço), imagens.
- **Saída**: Mensagem de sucesso ou erro.
- **Processo**:
  - As quintas registam-se inserindo os detalhes.
  - O sistema armazena o perfil da quinta e os dados da subscrição na base de dados.

##### 3.1.2 Pesquisa de Subscrição e Inscrição
- **Descrição**: Os utilizadores podem navegar pelas quintas e planos de subscrição disponíveis e inscrever-se para entregas regulares.
- **Entrada**: Localização, tipo de subscrição (semanal, quinzenal, etc.), tipo de produto.
- **Saída**: Lista de planos de subscrição correspondentes.
- **Processo**:
  - Os utilizadores inserem as suas preferências (localização, tipo de subscrição).
  - O sistema recupera os planos de subscrição correspondentes.
  - Os utilizadores podem selecionar uma subscrição e completar o processo de inscrição.

##### 3.1.3 Horário e Rastreamento de Entregas
- **Descrição**: Os utilizadores podem visualizar os seus horários de entrega futuros e acompanhar o estado das entregas.
- **Entrada**: ID do utilizador, ID da subscrição.
- **Saída**: Horário de entrega, atualizações de rastreamento.
- **Processo**:
  - Os utilizadores fazem login para visualizar os detalhes das suas subscrições.
  - O sistema exibe o horário de entrega e as informações de rastreamento.

##### 3.1.4 Gestão de Pagamentos
- **Descrição**: Os utilizadores podem pagar subscrições online. O sistema suporta vários métodos de pagamento (cartão de crédito, PayPal, etc.).
- **Entrada**: Detalhes do pagamento (cartão de crédito, gateway de pagamento).
- **Saída**: Mensagem de confirmação após o pagamento bem-sucedido.
- **Processo**:
  - Os utilizadores inscrevem-se para uma subscrição e inserem os detalhes de pagamento.
  - O sistema processa o pagamento através do gateway de pagamento.
  - A subscrição é ativada após o pagamento bem-sucedido.

##### 3.1.5 Notificações para Entregas e Feedback
- **Descrição**: Os utilizadores receberão notificações sobre entregas futuras e pedidos de feedback.
- **Entrada**: Data da entrega, gatilho para solicitação de feedback.
- **Saída**: E-mail ou notificação na aplicação.
- **Processo**:
  - O sistema envia lembretes antes de cada entrega.
  - Os utilizadores recebem notificações para enviar feedback após a entrega.

#### 3.2 Requisitos Não Funcionais

##### 3.2.1 Requisitos de Desempenho
- O sistema deve suportar até 1.000 utilizadores simultâneos com um tempo de resposta médio de 2 segundos.
- A funcionalidade de pesquisa de subscrições deve retornar os resultados em até 3 segundos.

##### 3.2.2 Requisitos de Segurança
- As informações de pagamento devem ser encriptadas utilizando métodos padrão da indústria (ex.: SSL/TLS para transporte, AES para armazenamento).
- Os dados de contas de utilizadores e quintas devem ser armazenados de forma segura e acessíveis apenas a indivíduos autorizados.

##### 3.2.3 Requisitos de Usabilidade
- A aplicação móvel deve ser intuitiva e exigir o mínimo de formação para que os utilizadores possam gerir as suas subscrições.
- Tanto as interfaces web como móveis devem suportar localização (inicialmente em inglês e francês).

##### 3.2.4 Confiabilidade
- O sistema deve ter uma disponibilidade de pelo menos 99,9%, permitindo no máximo 1 hora de indisponibilidade por mês.
- Os backups de dados devem ser realizados pelo menos uma vez por dia.

##### 3.2.5 Conformidade
- O sistema deve estar em conformidade com as regulamentações da GDPR para proteger os dados e a privacidade dos utilizadores.
- O sistema de pagamento deve estar em conformidade com o PCI-DSS para processamento seguro de pagamentos.

### 4. Requisitos de Interfaces Externas

#### 4.1 Interfaces de Utilizador
- **Interface Web**: Um design responsivo acessível por todos os navegadores modernos, permitindo que quintas e clientes gerem perfis, subscrições e pagamentos.
- **Interface Móvel**: Uma aplicação móvel nativa para iOS e Android, proporcionando uma experiência de utilizador otimizada para o gerenciamento de subscrições e rastreamento de entregas.

#### 4.2 Interfaces de Hardware
- A aplicação será hospedada em infraestrutura baseada na nuvem, e não será exigido hardware específico aos utilizadores finais além de um dispositivo com acesso
