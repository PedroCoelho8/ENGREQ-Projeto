using Domain.Amaps;

namespace BackendApi.Services.Interfaces;

public interface IAmapService
{
    Task<IEnumerable<Amap>> GetAmapsAsync();
}