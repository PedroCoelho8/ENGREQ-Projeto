using Domain.Co_produtores;

namespace BackendApi.Persistence.Dao.Interfaces;

public interface ICoprodutorDao
{
    Task<Coprodutor?> GetCoprodutorById(Guid coprodutorId);
    Task<IEnumerable<Coprodutor>> GetCoprodutoresAsync();
    Task<IEnumerable<Coprodutor>?> UpdateCoprodutores(IEnumerable<Coprodutor> coprodutores);
}