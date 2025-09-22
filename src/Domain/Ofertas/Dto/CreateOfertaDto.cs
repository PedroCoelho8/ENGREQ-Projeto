namespace Domain.Ofertas.Dto;

public class CreateOfertaDto
{
    public Guid ProdutorId { get; set; }
    public List<CreateProdutoOfertaDto> Produtos { get; set; }
    public List<CreateCabazOfertaDto> Cabazes { get; set; }
    public List<FormaPagamento> FormasPagamento { get; set; }
    public List<FormaFracionamento> FormasFracionamento { get; set; }
    public Guid PeriodoSubscricaoId { get; set; }
    public TipoOferta TipoOferta { get; set; }
    public Guid AmapId { get; set; }
}