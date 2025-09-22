using Domain.Co_produtores;

namespace BackendApi.Services.Interfaces;

public interface ICoprodutorService
{
    Task<Coprodutor?> GetCoprodutorByIdAsync(Guid coprodutorId);
    Task<IEnumerable<Coprodutor>> GetCoprodutoresAsync();
    Task<IEnumerable<Coprodutor>?> UpdateCoprodutores(IEnumerable<Coprodutor> coprodutores);
}