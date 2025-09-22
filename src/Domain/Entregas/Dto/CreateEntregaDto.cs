using Domain.Subscricoes.Dto;

namespace Domain.Entregas.Dto;

public class CreateEntregaDto
{
    public DateOnly DataEntrega { get; set; }
    public List<CreateProdutoQuantidadeDto> ProdutosQuantidades { get; set; }
    public Guid AmapId { get; set; }
}