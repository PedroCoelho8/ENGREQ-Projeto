using Domain.Entregas;
using Domain.Entregas.Dto;
using Domain.Ofertas;

namespace Domain.Subscricoes.Dto;

public class CreateSubscricaoDto
{
    public Guid IdCoprodutor { get; init; }
    public Guid IdOferta { get; init; }
    public Guid SubscriptionPeriodId { get; init; }
    public FormaPagamento FormaPagamento { get; init; }
    public FormaFracionamento FormaFracionamento { get; init; }
    public List<CreateEntregaDto> Entregas { get; init; }
    public Guid AmapId { get; set; }
}