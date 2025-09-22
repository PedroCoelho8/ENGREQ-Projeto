using BackendApi.Models.Produtos;

namespace Application.Models.Catalogo;
public sealed record GetCatalogoResponse(Guid Id,
List<GetProdutoResponse> Produtos,
List<GetCabazResponse> Cabazes);
