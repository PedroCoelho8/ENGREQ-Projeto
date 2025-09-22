INSERT INTO public."Catalogos"(
	"Id")
	VALUES ('4b9f8b88-f92c-4f1e-8d3b-8f3a9d5265ab');

INSERT INTO public."Produtos" 
("Id", "Nome", "Descricao", "Fotografia", "Preco", "UnidadeMedida", "CatalogoId")
VALUES 
('abf4e63e-09a2-4639-ad1e-90f1f04af40a', 'Produto 1', 'Descrição do Produto 1', decode('89504E470D0A1A0A0000000D49484452', 'hex'), 50.00, 'kg', '4b9f8b88-f92c-4f1e-8d3b-8f3a9d5265ab');

INSERT INTO public."Produtos" 
("Id", "Nome", "Descricao", "Fotografia", "Preco", "UnidadeMedida", "CatalogoId")
VALUES 
('6e2346ea-66e3-4c9c-854d-cf9cab43ce59', 'Produto 2', 'Descrição do Produto 2', decode('FFD8FFE000104A46494600010101006000600000', 'hex'), 75.00, 'litro', '4b9f8b88-f92c-4f1e-8d3b-8f3a9d5265ab');

INSERT INTO public."Produtos" 
("Id", "Nome", "Descricao", "Fotografia", "Preco", "UnidadeMedida", "CatalogoId")
VALUES 
('251dfc76-053f-42c9-bc84-a1b5e38459b9', 'Produto 3', 'Descrição do Produto 3', decode('424d36b21c00000000003604000028000000', 'hex'), 120.00, 'unidade', '4b9f8b88-f92c-4f1e-8d3b-8f3a9d5265ab');
