namespace BackendApi.Models.Produtos;
public sealed record UpdateProdutoRequest(
    string? Nome,
    string? Descricao,
    decimal? Preco,
    string? UnidadeMedida,
    IFormFile? Fotografia
);