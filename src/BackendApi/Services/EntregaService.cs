using BackendApi.Persistence.Dao.Interfaces;
using BackendApi.Services.Interfaces;
using Domain.Entregas;

namespace BackendApi.Services;

public class EntregaService(IEntregaDao entregaDao) : IEntregaService
{
    private readonly IEntregaDao _entregaDao = entregaDao ?? throw new ArgumentNullException(nameof(entregaDao));

    public async Task<IEnumerable<Entrega>> GetEntregasAsync()
    {
        return await _entregaDao.GetEntregasAsync();
    }

    public Task<IEnumerable<Entrega>> GetEntregasByDataAsync(DateOnly data)
    {
        return _entregaDao.GetEntregasByDataAsync(data);
    }

    public async Task<Entrega?> UpdateProdutosQuantidadesEntrega(Entrega entrega)
    {
        return await _entregaDao.UpdateProdutosQuantidadesEntrega(entrega);
    }
}