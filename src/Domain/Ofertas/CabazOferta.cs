using Domain.Ofertas.Errors;
using Domain.Produtos;
using FluentResults;

namespace Domain.Ofertas;

public class CabazOferta
{
    public Guid OfertaId { get; set; }
    public Guid CabazId { get; set; }
    public Cabaz Cabaz { get; set; }
    public DateOnly DataEntrega { get; set; }
}