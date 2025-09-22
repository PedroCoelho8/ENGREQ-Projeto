INSERT INTO public."Catalogos"(
	"Id")
	VALUES ('4b9f8b88-f92c-4f1e-8d3b-8f3a9d5265ab');

INSERT INTO public."Produtos" 
("Id", "Nome", "Descricao", "Fotografia", "Preco", "UnidadeMedida", "CatalogoId", "AmapId")
VALUES 
('abf4e63e-09a2-4639-ad1e-90f1f04af40a', 'Produto 1', 'Descrição do Produto 1', decode('89504E470D0A1A0A0000000D49484452', 'hex'), 50.00, 'kg', '4b9f8b88-f92c-4f1e-8d3b-8f3a9d5265ab', 'ca8a4bff-f29f-488b-ac75-0d37c8aae644');

INSERT INTO public."Produtos" 
("Id", "Nome", "Descricao", "Fotografia", "Preco", "UnidadeMedida", "CatalogoId", "AmapId")
VALUES 
('6e2346ea-66e3-4c9c-854d-cf9cab43ce59', 'Produto 2', 'Descrição do Produto 2', decode('FFD8FFE000104A46494600010101006000600000', 'hex'), 75.00, 'litro', '4b9f8b88-f92c-4f1e-8d3b-8f3a9d5265ab', 'ca8a4bff-f29f-488b-ac75-0d37c8aae644');

INSERT INTO public."Produtos" 
("Id", "Nome", "Descricao", "Fotografia", "Preco", "UnidadeMedida", "CatalogoId", "AmapId")
VALUES 
('251dfc76-053f-42c9-bc84-a1b5e38459b9', 'Produto 3', 'Descrição do Produto 3', decode('424d36b21c00000000003604000028000000', 'hex'), 120.00, 'unidade', '4b9f8b88-f92c-4f1e-8d3b-8f3a9d5265ab', 'ca8a4bff-f29f-488b-ac75-0d37c8aae644');

INSERT INTO public."Cabazes"(
	"Id", "Nome", "Descricao", "Preco", "UnidadeMedida", "Fotografia", "CatalogoId", "AmapId")
	VALUES ('3fc62ec4-3228-42f6-8dbe-4f1aaf07a052', 'Cabaz1', 'Descrição de Cabaz 1', 245.00, 'kg', decode('424d36b21c00000000003604000028000000', 'hex'), '4b9f8b88-f92c-4f1e-8d3b-8f3a9d5265ab', 'ca8a4bff-f29f-488b-ac75-0d37c8aae644'),
	('9ad70671-0b7f-4aaf-b1fa-8cb6a77cc2a4', 'Cabaz2', 'Descrição de Cabaz 2', 195.00, 'kg', decode('424d36b21c00000000003604000028000000', 'hex'), '4b9f8b88-f92c-4f1e-8d3b-8f3a9d5265ab', 'ca8a4bff-f29f-488b-ac75-0d37c8aae644');

INSERT INTO public."CabazProduto"(
	"CabazId", "ProdutosId")
	VALUES ('3fc62ec4-3228-42f6-8dbe-4f1aaf07a052', 'abf4e63e-09a2-4639-ad1e-90f1f04af40a'),
	('3fc62ec4-3228-42f6-8dbe-4f1aaf07a052', '6e2346ea-66e3-4c9c-854d-cf9cab43ce59'),
	('3fc62ec4-3228-42f6-8dbe-4f1aaf07a052', '251dfc76-053f-42c9-bc84-a1b5e38459b9'),
	('9ad70671-0b7f-4aaf-b1fa-8cb6a77cc2a4', '6e2346ea-66e3-4c9c-854d-cf9cab43ce59'),
	('9ad70671-0b7f-4aaf-b1fa-8cb6a77cc2a4', '251dfc76-053f-42c9-bc84-a1b5e38459b9');

INSERT INTO public."SubscriptionPeriod" 
("Id", "StartDate", "EndDate", "DeliveryDates", "AmapId")
VALUES 
('3fa85f64-5717-4562-b3fc-2c963f66afa6', 
 '2025-01-01', 
 '2025-03-31', 
 ARRAY['2025-02-01','2025-03-01','2025-03-31']::date[],
 'ca8a4bff-f29f-488b-ac75-0d37c8aae644');

 INSERT INTO public."SubscriptionPeriod" 
("Id", "StartDate", "EndDate", "DeliveryDates", "AmapId")
VALUES 
('5c71f963-d3c3-4f25-9663-f6c928e9761f', 
 '2025-04-01', 
 '2025-06-30', 
 ARRAY['2025-05-01','2025-06-01','2025-06-30']::date[],
 'ca8a4bff-f29f-488b-ac75-0d37c8aae644');

INSERT INTO public."Coprodutores"(
    "Id", "Nome", "Email", "IBAN", "NumeroTelefone", "AmapId")
VALUES
    ('3f8c3e92-9af6-4b4a-b9f8-47c9b91e6b59', 'John Doe', 'john.doe@example.com', 'GB29NWBK60161331926819', '+1234567890', 'ca8a4bff-f29f-488b-ac75-0d37c8aae644');

INSERT INTO public."ContaCorrente"(
	"Id", "CoprodutorId", "Saldo", "AmapId")
VALUES
	('9ed5c464-cea4-4d7e-9673-e00d312a1f79','3f8c3e92-9af6-4b4a-b9f8-47c9b91e6b59','0.0','ca8a4bff-f29f-488b-ac75-0d37c8aae644');

INSERT INTO public."Produtores"(
    "Id", "Nome", "Email", "IBAN", "NumeroTelefone", "CatalogoId", "AmapId")
VALUES
    ('db67b1e6-6c5d-4d84-a4ea-9fb5c4e34ad6', 'Bob Producer', 'bob.producer@example.com', 'ES7921000813610123456789', '+1098765432', '4b9f8b88-f92c-4f1e-8d3b-8f3a9d5265ab', 'ca8a4bff-f29f-488b-ac75-0d37c8aae644');

INSERT INTO public."Ofertas"(
	"Id", "ProdutorId", "FormasPagamento", "FormasFracionamento", "PeriodoSubscricaoId", "TipoOferta", "AmapId")
	VALUES ('5e8371a9-9235-4b45-8a4d-91c3456789ab', 'db67b1e6-6c5d-4d84-a4ea-9fb5c4e34ad6', '{0, 1}', '{0, 1}', '3fa85f64-5717-4562-b3fc-2c963f66afa6', 0, 'ca8a4bff-f29f-488b-ac75-0d37c8aae644');

INSERT INTO public."ProdutosOferta"(
	"OfertaId", "ProdutoId", "DataEntrega")
	VALUES ('5e8371a9-9235-4b45-8a4d-91c3456789ab', 'abf4e63e-09a2-4639-ad1e-90f1f04af40a', '2025-02-01'),
	('5e8371a9-9235-4b45-8a4d-91c3456789ab', 'abf4e63e-09a2-4639-ad1e-90f1f04af40a', '2025-03-01'),
	('5e8371a9-9235-4b45-8a4d-91c3456789ab', 'abf4e63e-09a2-4639-ad1e-90f1f04af40a', '2025-03-31'),
	('5e8371a9-9235-4b45-8a4d-91c3456789ab', '6e2346ea-66e3-4c9c-854d-cf9cab43ce59', '2025-02-01'),
	('5e8371a9-9235-4b45-8a4d-91c3456789ab', '6e2346ea-66e3-4c9c-854d-cf9cab43ce59', '2025-03-01');

INSERT INTO public."Notificacoes"(
    "Id", "Title", "Message", "CreatedAt", "IsRead", "UserId", "SubscriptionPeriodId", "AmapId")
VALUES
    ('9b3a826f-5a34-4d91-87f4-cfd9238ff437',
     'Novo Período de Subscrição',
     'Foi criado um novo período de susbcrição de 01/01/2025 até 31/03/2025. As datas de entrega são as seguintes: 01/02/2025, 01/03/2025, 31/03/2025.',
     '2024-01-01 00:00:00',
     false,
     null,
     '3fa85f64-5717-4562-b3fc-2c963f66afa6',
	 'ca8a4bff-f29f-488b-ac75-0d37c8aae644');


INSERT INTO public."Notificacoes"(
    "Id", "Title", "Message", "CreatedAt", "IsRead", "UserId", "SubscriptionPeriodId", "AmapId")
VALUES
    ('7b9d45a7-02d4-4137-8c85-e563cb2a7d7d',
     'Novo Período de Subscrição',
     'Foi criado um novo período de susbcrição de 01/04/2025 até 30/06/2025. As datas de entrega são as seguintes: 01/05/2025, 01/06/2025, 30/06/2025.',
     '2024-01-01 00:00:00',
     false,
     null,
     '5c71f963-d3c3-4f25-9663-f6c928e9761f',
	 'ca8a4bff-f29f-488b-ac75-0d37c8aae644');

INSERT INTO public."Gestores"(
	"Id", "Nome", "AmapId")
	VALUES ('51b2a4b4-7eb4-426d-9efc-34fbef8207aa', 'Sarah Mitchell', 'ca8a4bff-f29f-488b-ac75-0d37c8aae644');

INSERT INTO public."Users"(
	"Id", "Username", "Password", "Role", "AmapId")
	VALUES
	('db67b1e6-6c5d-4d84-a4ea-9fb5c4e34ad6', 'produtor', '$2a$11$TGX26E4spBdnDCFhDQX0Y.TYA/OvYUI9YrtQG9iUxcOpSsr7Wiq6S', 'Produtor', 'ca8a4bff-f29f-488b-ac75-0d37c8aae644'),
	('3f8c3e92-9af6-4b4a-b9f8-47c9b91e6b59', 'coprodutor', '$2a$11$WoYJHHodX2Qf096LtgMiNuBmw7155b0ohvcyjJIvy1wsdZWUbJ79q', 'CoProdutor', 'ca8a4bff-f29f-488b-ac75-0d37c8aae644'),
	('51b2a4b4-7eb4-426d-9efc-34fbef8207aa', 'gestor', '$2a$11$GhDs48eAHWBYDrux6RREZeNwS.VXBcryPMpvp.ImlgFtmufNlABkW', 'Gestor', 'ca8a4bff-f29f-488b-ac75-0d37c8aae644');

INSERT INTO public."Amaps"(
	"Id", "Nome")
	VALUES ('ca8a4bff-f29f-488b-ac75-0d37c8aae644', 'AMAP Porto'),
	('0e495765-5d75-40c6-b012-1d20a6254e6a', 'AMAP Gaia'),
	('44574cb9-7f03-4bb9-818a-ba8a8deaeccb', 'AMAP Famalicão');