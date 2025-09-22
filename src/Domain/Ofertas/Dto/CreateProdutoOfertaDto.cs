namespace Domain.Ofertas.Dto;

public class CreateProdutoOfertaDto
{
    public Guid ProdutoId { get; set; }
    public DateOnly DataEntrega { get; set; }
    public Guid AmapId { get; set; }
}