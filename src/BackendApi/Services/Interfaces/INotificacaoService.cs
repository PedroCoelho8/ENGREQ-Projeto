using Domain.Notificacoes;
using Domain.Co_produtores;
using Domain.Subscricoes;

namespace BackendApi.Services;

public interface INotificacaoService
{
    Task AddNotificationAsync(Notificacao notificacao);
    Task<IEnumerable<Notificacao>> GetAllNotificationsAsync();
    Task<IEnumerable<Notificacao>> GetNotificationsByCoprodutorIdAsync(Guid coprodutorId);
    Task<IEnumerable<Notificacao>> GetNotificationsBySubscriptionPeriodIdAsync(Guid subscriptionPeriodId);
    
}