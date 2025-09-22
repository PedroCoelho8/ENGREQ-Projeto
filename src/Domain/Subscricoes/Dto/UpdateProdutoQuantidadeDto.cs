namespace Domain.Subscricoes.Dto;

public class UpdateProdutoQuantidadeDto
{
    public Guid ProdutoId { get; set; }
    public int Quantidade { get; set; }
}