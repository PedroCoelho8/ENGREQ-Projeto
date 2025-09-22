using BackendApi.Persistence.Dao;
using BackendApi.Persistence.Dao.Interfaces;
using BackendApi.Services.Interfaces;
using Domain.Co_produtores;

namespace BackendApi.Services;

public class CoprodutorService(ICoprodutorDao coprodutorDao) : ICoprodutorService
{
    private readonly ICoprodutorDao _coprodutorDao = coprodutorDao ?? throw new ArgumentNullException(nameof(coprodutorDao));
    
    public async Task<Coprodutor?> GetCoprodutorByIdAsync(Guid coprodutorId)
    {
        return await _coprodutorDao.GetCoprodutorById(coprodutorId);
    }

    public async Task<IEnumerable<Coprodutor>> GetCoprodutoresAsync()
    {
        return await _coprodutorDao.GetCoprodutoresAsync();
    }

    public async Task<IEnumerable<Coprodutor>?> UpdateCoprodutores(IEnumerable<Coprodutor> coprodutores)
    {
        return await _coprodutorDao.UpdateCoprodutores(coprodutores);
    }
}