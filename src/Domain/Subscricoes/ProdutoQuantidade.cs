using Domain.Produtos;

namespace Domain.Subscricoes;

public class ProdutoQuantidade
{
    public Guid EntregaId { get; set; }
    public Guid ProdutoId { get; set; }
    public Produto Produto { get; set; }
    public int Quantidade { get; set; }
}