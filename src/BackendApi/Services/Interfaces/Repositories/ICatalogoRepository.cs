using Domain.Catalogos;
using Domain.Produtos;

namespace BackendApi.Services.Interfaces.Repositories
{
    public interface ICatalogoRepository
    {
        Task<Catalogo?> GetByIdAsync(Guid catalogoId, CancellationToken cancellationToken);

        Task<Produto?> GetProdutoByIdAsync(Guid catalogoId, Guid produtoId, CancellationToken cancellationToken);

        Task<Cabaz?> GetCabazByIdAsync(Guid catalogoId, Guid cabazId, CancellationToken cancellationToken = default);
        Task<List<Produto>> GetProdutosAsync(Guid catalogoId, CancellationToken cancellationToken = default);
        Task<List<Cabaz>> GetcabazesAsync(Guid catalogoId, CancellationToken cancellationToken = default);
    }
}