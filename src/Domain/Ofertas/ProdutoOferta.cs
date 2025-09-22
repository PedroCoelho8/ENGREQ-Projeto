using Domain.Produtos;

namespace Domain.Ofertas;

public class ProdutoOferta
{
    public Guid OfertaId { get; set; }
    public Guid ProdutoId { get; set; }
    public Produto Produto { get; set; }
    public DateOnly DataEntrega { get; set; }
}
