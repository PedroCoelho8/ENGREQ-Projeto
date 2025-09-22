using Domain.Ofertas;

namespace BackendApi.Models.Oferta;
public sealed record CreateOfertaRequest(
   List<CreateProdutoOfertaRequest> CreateProdutoOfertaRequests,
   List<CreateCabazOfertaRequest> CreateCabazOfertaRequests,
   List<DateOnly> DatasEntrega,
   List<FormaPagamento> FormaPagamento,
   List<FormaFracionamento> FormaFracionamentos
);