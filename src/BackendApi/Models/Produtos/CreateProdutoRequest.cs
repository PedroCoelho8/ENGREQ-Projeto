namespace BackendApi.Models.Produtos;
public sealed record CreateProdutoRequest(
    string Nome,
    string Descricao,
    decimal Preco,
    string UnidadeMedida,
    IFormFile? Fotografia = null
);