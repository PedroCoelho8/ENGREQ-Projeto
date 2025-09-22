namespace BackendApi.Models.Oferta;
public sealed record CreateCabazOfertaRequest(
   Guid Id,
   List<DateOnly> DatasEntrega
);