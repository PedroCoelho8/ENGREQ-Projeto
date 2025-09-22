using BackendApi.Persistence.Dao.Interfaces;
using Domain.Notificacoes;
using Domain.Co_produtores;
using Domain.Subscricoes;

namespace BackendApi.Services;

public class NotificacaoService : INotificacaoService
{
    private readonly INotificacaoDao _notificacaoDao;

    public NotificacaoService(INotificacaoDao notificacaoDao)
    {
        _notificacaoDao = notificacaoDao;
    }

    public async Task AddNotificationAsync(Notificacao notificacao)
    {
        await _notificacaoDao.AddNotificationAsync(notificacao);
    }

    public async Task<IEnumerable<Notificacao>> GetAllNotificationsAsync()
    {
        return await _notificacaoDao.GetAllAsync();
    }

    public async Task<IEnumerable<Notificacao>> GetNotificationsByCoprodutorIdAsync(Guid coprodutorId)
    {
        return await _notificacaoDao.GetNotificationsByCoprodutorIdAsync(coprodutorId);
    }

    public async Task<IEnumerable<Notificacao>> GetNotificationsBySubscriptionPeriodIdAsync(Guid subscriptionPeriodId)
    {
        return await _notificacaoDao.GetNotificationsBySubscriptionPeriodIdAsync(subscriptionPeriodId);
    }
    
    
}