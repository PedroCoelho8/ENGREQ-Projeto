using Domain.Produtores;

namespace BackendApi.Services.Interfaces.Repositories
{
    public interface IProdutorRepository
    {
        Task<Produtor?> GetByIdAsync(Guid produtorId, CancellationToken cancellationToken);
        Task<IEnumerable<Produtor>> GetAllAsync();
    }
}