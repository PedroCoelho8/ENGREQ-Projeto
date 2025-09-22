Modificar a aplicação para suportar várias AMAPs
    Periodo de subscrição
        Adicionar identificador da AMAP (A analisar)
    Duvidas
        A aplicação deve permitir um coprodutor visualizar ofertas, fazer subscrições em várias AMAPs?
        A aplicação deve permitir um coprodutor registar-se em varias AMAPs?

     
Autenticação (Ruben) (Provider Auth0, Switch case, Guardar na BD a pass e username)
    Produtor
        (Catalogos, Entregas Produtor, Ofertas + Criação de oferta)
    Coprodutor
        (Ofertas, Subscrições)
    Gestor AMAP
        (Periodos de subscrição, Pagamentos, Consultar Kpis)

Ponto 2
    Periodo de subscrição -> 
        *As datas de pagamento têm que ser definidas na criação* (Perguntar ao stor)
        Notificações 1 Ticket
            Adicionar página de notificações (Tabela simples com todas as notificações)
    
Ponto 1 e 9 (Francisco)
    Catalogos:
    Adicionar Produto e Adicionar Cabaz numa página diferente
    Adicionar Cabaz -> 
        Seleção de produtos ser uma tabela como em criação de subscrição (Com checkbox para selecionar cada produto)
        Idealmente adicionar uma barra de pesquisa
    Adicionar Fotografias a produtos -> Último da prioridades
    Adicionar Categoria a Produtos -> Último da prioridade

Ponto 5 e 8 (Pedro) 1 Ticket
    Pagamentos ->
        Visualizar detalhes mostrar todos os pagamentos (Pendentes e Finalizados)
            Mostrar o nome do remetente e destinatario
        Mudar nome do botão de refresh para "Calcular valores de conta-correntes"

Ponto 6 (Gonçalo) 1 Ticket
    Entregas Produtor ->
        Botão de visualizar detalhes redireciona para outra página com o seguinte:
            Tabela com todas as entregas daquela data
                Colunas: Nome do coprodutor, Botão de visualizar produtos (Usar o botão de visualizar detalhes já existente)

Ponto 7 (Francisco)

Ponto 3 (Gonçalo)

Pontos do enunciado completos : Ponto2, Ponto1&9(backend), Ponto4, Ponto6(backend)
Pontos do enunciado semi-completos : Ponto1&9(frontend), Ponto3, Ponto6(frontend), Ponto5&Ponto8
Pontos do enunciado por começar: Ponto7

Relatório:
    Modelo de dominio
    Story Mapping
    Tecnologias (?)
    Requisitos não funcionais e como nos certificamos que eram cumpridos

Requisitos não funcionais:
    Jmeter (Pedro) -> Load e/ou stress test dos endpoints da API
    Sonarqube (Gonçalo) -> Demonstar que existe test coverage (Controller e Services)
    Modularidade -> Frontend design por componentes/ Backend Dependency Injection, etc
    REQ-QA-12 Autenticação -> Retirar isto


Duvidas:
    As datas de pagamento têm que ser definidas na criação do periodo de subscrição? No enunciado não está assim descrito
    A aplicação deve permitir um coprodutor visualizar ofertas, fazer subscrições em várias AMAPs?
    A aplicação deve permitir um coprodutor registar-se em varias AMAPs?