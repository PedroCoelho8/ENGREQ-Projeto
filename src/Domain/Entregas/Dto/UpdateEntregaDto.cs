using Domain.Subscricoes.Dto;

namespace Domain.Entregas.Dto;

public class UpdateEntregaDto
{
    public Guid Id { get; set; }
    public Guid SubscricaoId { get; set; }
    public DateOnly DataEntrega { get; set; }
    public List<UpdateProdutoQuantidadeDto> ProdutosQuantidades { get; set; }
    public Guid AmapId { get; set; }
}