namespace Domain.Ofertas.Dto;

public class CreateCabazOfertaDto
{
    public Guid CabazId { get; set; }
    public DateOnly DataEntrega { get; set; }
    public Guid AmapId { get; set; }
}