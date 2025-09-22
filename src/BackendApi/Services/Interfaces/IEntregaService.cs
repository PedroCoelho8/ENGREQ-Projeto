using Domain.Entregas;

namespace BackendApi.Services.Interfaces;

public interface IEntregaService
{
    Task<IEnumerable<Entrega>> GetEntregasAsync();
    Task<IEnumerable<Entrega>> GetEntregasByDataAsync(DateOnly data);
    Task<Entrega?> UpdateProdutosQuantidadesEntrega(Entrega entrega);
}