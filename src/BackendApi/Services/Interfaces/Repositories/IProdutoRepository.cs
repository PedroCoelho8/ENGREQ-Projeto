using Domain.Produtos;

namespace BackendApi.Services.Interfaces.Repositories
{
    public interface IProdutoRepository
    {
        Task<Produto?> GetByIdAsync(Guid produtoId, CancellationToken cancellationToken);
        Task<IEnumerable<Produto>> GetByIdsAsync(IEnumerable<Guid> produtoIds);
    }
}