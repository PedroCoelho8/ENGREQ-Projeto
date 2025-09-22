namespace BackendApi.Models.Oferta;
public sealed record CreateProdutoOfertaRequest(
   Guid Id,
   List<DateOnly> DatasEntrega
);