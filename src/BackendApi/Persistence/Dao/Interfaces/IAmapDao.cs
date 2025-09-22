using Domain.Amaps;

namespace BackendApi.Persistence.Dao.Interfaces;

public interface IAmapDao
{
    Task<IEnumerable<Amap>> GetAmapsAsync();
}