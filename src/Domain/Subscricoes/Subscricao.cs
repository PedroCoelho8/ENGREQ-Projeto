using Domain.Co_produtores;
using Domain.Entregas;
using Domain.Ofertas;
using Domain.Pagamentos;
using Domain.Produtos;
using Domain.Subscricoes.Dto;

namespace Domain.Subscricoes;

public class Subscricao
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public Guid IdCoprodutor { get; init; }
    public Coprodutor Coprodutor { get; init; }
    public Guid IdOferta { get; init; }
    public Guid SubscriptionPeriodId { get; init; }
    public EstadoSubscricao EstadoSubscricao { get; set; }
    public FormaPagamento FormaPagamento { get; init; }
    public FormaFracionamento FormaFracionamento { get; init; }
    public List<Pagamento> Pagamentos { get; set; }
    public List<Entrega> Entregas { get; init; }
    public Guid AmapId { get; set; }
}