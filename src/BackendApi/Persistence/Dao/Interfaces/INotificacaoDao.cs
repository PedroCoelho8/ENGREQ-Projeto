using Domain.Notificacoes;

namespace BackendApi.Persistence.Dao.Interfaces;

    public interface INotificacaoDao
    {
        Task AddNotificationAsync(Notificacao notificacao);
        Task<IEnumerable<Notificacao>> GetAllAsync();
        Task<IEnumerable<Notificacao>> GetNotificationsByCoprodutorIdAsync(Guid coprodutorId);
        Task<IEnumerable<Notificacao>> GetNotificationsBySubscriptionPeriodIdAsync(Guid subscriptionPeriodId);
    }
