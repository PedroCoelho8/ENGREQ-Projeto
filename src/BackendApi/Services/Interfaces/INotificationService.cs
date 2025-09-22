using Domain.Produtores;
using Domain.Subscricoes;
using Domain.Entregas;
using Domain.Produtos;
using Domain.Co_produtores;

namespace BackendApi.Services.Interfaces;

public interface INotificationService
{
    Task SendNewSubscriptionPeriodNotificationAsync(SubscriptionPeriod subscriptionPeriod);
    Task SendEntregaUpdatedNotificationAsync(Entrega entrega, IDictionary<Guid, int> produtosQuantidadesAntigas, IEnumerable<Produto> produtosAlterados, IEnumerable<Coprodutor> coProdutores);
}