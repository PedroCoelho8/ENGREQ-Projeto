using Domain.Entregas;

namespace BackendApi.Persistence.Dao.Interfaces;

public interface IEntregaDao
{
    Task<Entrega?> UpdateProdutosQuantidadesEntrega(Entrega entrega);
    Task<IEnumerable<Entrega>> GetEntregasAsync();
    Task<IEnumerable<Entrega>> GetEntregasByDataAsync(DateOnly data);
}