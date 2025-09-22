using Domain.Produtos;

namespace BackendApi.Models.Produtos;

public sealed record CreateCabazRequest(
    string Nome,
    string Descricao,
    decimal Preco
    // string UnidadeMedida,
    // byte[]? Fotografia = null
);