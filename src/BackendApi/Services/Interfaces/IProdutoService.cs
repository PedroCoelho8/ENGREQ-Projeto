using Domain.Produtos;


namespace BackendApi.Services.Interfaces
{
    public interface IProdutoService
    {
        Task<IEnumerable<Produto>> GetProdutosByIdAsync(IEnumerable<Guid> produtoIds);
    }
}
