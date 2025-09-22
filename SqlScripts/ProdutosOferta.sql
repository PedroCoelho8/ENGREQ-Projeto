INSERT INTO public."ProdutosOferta"(
	"Id", "Nome", "Descricao", "Fotografia", "Preco", "UnidadeMedida", "DatasEntregas", "OfertaId")
	VALUES 
	('926ef91f-f306-4969-bd2b-0001113aa2eb', 'Produto 1', 'Descrição do Produto 1', decode('89504E470D0A1A0A0000000D49484452', 'hex'), 50.00, 'kg', '{2025-02-01,2025-03-01,2025-03-31}', '5e8371a9-9235-4b45-8a4d-91c3456789ab'),
	('ac34fdd0-6cbb-49c9-9e2a-d5a81e43e19d', 'Produto 2', 'Descrição do Produto 2', decode('FFD8FFE000104A46494600010101006000600000', 'hex'), 75.00, 'kg', '{2025-02-01,2025-03-01,2025-03-31}', '5e8371a9-9235-4b45-8a4d-91c3456789ab');