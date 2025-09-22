namespace BackendApi.Models.Produtos;

public sealed record GetCabazResponse(Guid Id,
    string Nome,
    string Descricao,
    decimal Preco,
    string UnidadeMedida,
    List<GetProdutoResponse> Produtos,
    byte[]? Fotografia = null
);