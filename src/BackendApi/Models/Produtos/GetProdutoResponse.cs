namespace BackendApi.Models.Produtos;

public sealed record GetProdutoResponse(Guid Id,
string Nome,
string Descricao,
decimal Preco,
string UnidadeMedida,
byte[]? FotografiaBase64  = null
);