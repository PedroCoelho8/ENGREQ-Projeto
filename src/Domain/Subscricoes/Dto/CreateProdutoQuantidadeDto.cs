namespace Domain.Subscricoes.Dto;

public class CreateProdutoQuantidadeDto
{
    public Guid ProdutoId { get; set; }
    public int Quantidade { get; set; }
}