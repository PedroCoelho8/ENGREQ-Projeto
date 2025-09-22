using System.Text.Json.Serialization;
using Domain.Subscricoes;

namespace Domain.Entregas;

public class Entrega
{
    public Guid Id { get; set; }
    public Guid SubscricaoId { get; set; }
    public DateOnly DataEntrega { get; set; }
    public EstadoEntrega EstadoEntrega { get; set; }
    public List<ProdutoQuantidade> ProdutosQuantidades { get; set; }
    public Guid AmapId { get; set; }
}