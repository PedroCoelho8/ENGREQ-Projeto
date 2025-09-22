using BackendApi.Persistence.Dao.Interfaces;
using BackendApi.Services.Interfaces;
using Domain.Amaps;

namespace BackendApi.Services;

public class AmapService(IAmapDao amapDao) : IAmapService
{
    private readonly IAmapDao _amapDao = amapDao ?? throw new ArgumentNullException(nameof(amapDao));
    
    public async Task<IEnumerable<Amap>> GetAmapsAsync()
    {
        return await _amapDao.GetAmapsAsync();
    }
}