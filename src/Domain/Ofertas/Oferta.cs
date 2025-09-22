using Domain.Catalogos.Errors;
using Domain.Ofertas.Errors;
using Domain.Produtores;
using Domain.Subscricoes;
using FluentResults;

namespace Domain.Ofertas;

public class Oferta
{
    public Guid Id { get; set; }
    public Guid ProdutorId { get; set; }
    public Produtor Produtor { get; set; }
    public List<ProdutoOferta> Produtos { get; set; }
    public List<CabazOferta> Cabazes { get; set; }
    public List<FormaPagamento> FormasPagamento { get; set; }
    public List<FormaFracionamento> FormasFracionamento { get; set; }
    public Guid PeriodoSubscricaoId { get; set; }
    public SubscriptionPeriod PeriodoSubscricao { get; set; }
    public TipoOferta TipoOferta { get; set; }
    public Guid AmapId { get; set; }
}