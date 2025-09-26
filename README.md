# ENGREQ-Projeto — Engenharia de Requisitos para Solução FAIR-AMAP/CSA

## Contexto

Este repositório corresponde ao projeto prático da unidade curricular de **Engenharia de Requisitos** do Mestrado em Engenharia Informática (ISEP, 2024/2025). O desafio consiste em especificar os requisitos de uma solução informática inovadora para facilitar o escoamento e comercialização de bens alimentares produzidos localmente, no contexto das AMAP/CSA, alinhado com os Objetivos do Desenvolvimento Sustentável da Agenda 2030.

A solução é promovida pela FAIR Software Solutions, com a missão de:
- Apoiar o escoamento e distribuição de produtos de pequenos produtores;
- Facilitar o planeamento de consumo e subscrição por “co-produtores”;
- Gerir múltiplas AMAPs/CSAs numa plataforma centralizada;
- Promover práticas sustentáveis e regeneradoras na cadeia alimentar.

## Processo e Metodologia

O levantamento e especificação de requisitos segue as melhores práticas da Engenharia de Requisitos, incluindo:
- Simulação de sessões de levantamento com stakeholders (docentes assumindo papéis do cliente);
- Planeamento incremental e adaptação contínua, com registo detalhado no repositório (atas, backlog, artefactos, etc.);
- Uso de técnicas como **story mapping**, definição de prioridades e justificação das escolhas;
- Separação clara de papéis: Product Owner, Scrum Master, Developers, etc.;
- Adoção (sempre que possível) de práticas ágeis (Scrum) e desenvolvimento iterativo;

## Entregáveis

- **Documento de especificação**, refletindo:
  - Descrição geral do sistema e contexto
  - Funcionalidades detalhadas
  - Interfaces externas e requisitos não funcionais
  - Priorização das funcionalidades e justificações
  - Estimativa de esforço por funcionalidade
  - Planeamento, distribuição de papéis e registo do processo
- **Product Backlog** inicial e atualizado por sprint
- **Story Mapping** por funcionalidade
- **Registos de reuniões**, atas e decisões
- **Artefactos auxiliares**: diagramas, modelos de dados, wireframes (se aplicável)

## Funcionalidades Principais (exemplo Sprint 1)

1. **Catálogo de Produtos**: Permitir ao produtor definir produtos (nome, descrição, fotografia, preço, unidades, simples/composto).
2. **Período de Subscrição**: Gestor define períodos, datas de entrega, e notificação automática aos produtores.
3. **Oferta de Produtos**: Produtor associa produtos a datas, define formas de pagamento e fracionamento.
4. **Subscrição de Ofertas**: Co-produtor subscreve ofertas, seleciona produtos, quantidades e pagamentos.
5. **Cálculo de Valores**: Gestor calcula valores a pagar/receber, com base nas subscrições e pagamentos realizados.
6. **Entrega de Produtos**: Produtor regista entregas e ajusta quantidades.
7. **KPIs de Gestão**: Consultar métricas críticas (por produtor, por entrega, médias, etc.).
8. **Conta-corrente**: Calcular diferenças entre valores pagos e entregas, mantendo saldo atualizado.

## Requisitos Não Funcionais

- Usabilidade e acessibilidade para perfis diversos
- Disponibilidade em plataformas de livre acesso
- Resiliência a falhas de rede 
- Cumprimento dos princípios REST na API
- Segurança e privacidade dos dados
- Escalabilidade para múltiplas AMAPs

## Tecnologias


- Ferramentas de gestão de requisitos Jira
- Plataformas de colaboração Google Drive,
- Documentação e versionamento com GitHub

## Organização do Repositório

- `docs/` — Documentação principal e artefactos
- `backlog/` — Product backlog, story mapping e atas de reuniões
- `artefactos/` — Diagramas, wireframes, modelos
- `src/` — Protótipo ou MVP (caso aplicável)
- `README.md` — Este documento

---

> **Engenharia de Requisitos — Mestrado em Engenharia Informática, ISEP 2024/2025**  
> Projeto em grupo — FAIR-AMAP/CSA  
