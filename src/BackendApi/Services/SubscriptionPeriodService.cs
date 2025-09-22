using BackendApi.Persistence.Dao.Interfaces;
using BackendApi.Services.Interfaces;
using Domain.Subscricoes;
using Domain.Notificacoes;
using FluentValidation;
namespace BackendApi.Services;

public class SubscriptionPeriodService(
    ISubscriptionPeriodDao subscriptionPeriodDao,
    IValidator<SubscriptionPeriod?> periodValidator,
    INotificationService notificationService,
    INotificacaoDao notificacaoDao
    ) : ISubscriptionPeriodService
{
    private readonly INotificacaoDao _notificacaoDao = notificacaoDao ?? throw new ArgumentNullException(nameof(notificacaoDao));
    private readonly ISubscriptionPeriodDao _subscriptionPeriodDao = subscriptionPeriodDao ?? throw new ArgumentNullException(nameof(subscriptionPeriodDao));
    private readonly IValidator<SubscriptionPeriod?> _periodValidator = periodValidator ?? throw new ArgumentNullException(nameof(periodValidator));
    private readonly INotificationService _notificationService = notificationService ?? throw new ArgumentNullException(nameof(notificationService));
    public async Task<SubscriptionPeriod?> CreateSubscriptionPeriodAsync(SubscriptionPeriod period)
    {
        var validationResult = await _periodValidator.ValidateAsync(period);

        if (!validationResult.IsValid)
        {
            return null;
        }

        var createdSubscriptionPeriod = await _subscriptionPeriodDao.CreatePeriodAsync(period);

        if (createdSubscriptionPeriod == null)
        {
            return null;
        }
        
        //Envio email
        await _notificationService.SendNewSubscriptionPeriodNotificationAsync(createdSubscriptionPeriod);
        
        //Passar a lista de delivery dates para uma string
        var deliveryDatesString = string.Join(", ", period.DeliveryDates.Select(d => d.ToString("dd/MM/yyyy")));

        // Cria a notificação associada ao período
        var notificacao = Notificacao.CreateForSubscriptionPeriod(
            "Novo Período de Subscrição",
            $"Foi criado um novo período de subscrição de {period.StartDate} até {period.EndDate}. As datas de entrega são as seguintes: {deliveryDatesString}",
            period.Id // Passa o ID do período de subscrição
        );

        // Salva a notificação no banco de dados
        await _notificacaoDao.AddNotificationAsync(notificacao);

        return createdSubscriptionPeriod;
    }

    public async Task<IEnumerable<SubscriptionPeriod>> GetSubscriptionPeriodsAsync(Guid amapId)
    {
        return await _subscriptionPeriodDao.GetSubscriptionPeriodsAsync(amapId);
    }

    public async Task<SubscriptionPeriod?> GetSubscriptionPeriodByIdAsync(Guid periodId, Guid amapId)
    {
        var subscriptionPeriod = await _subscriptionPeriodDao.GetSubscriptionPeriodByIdAsync(periodId, amapId);

        return subscriptionPeriod;
    }

    public async Task<SubscriptionPeriod?> GetCurrentSubscriptionPeriodAsync(Guid amapId)
    {
        return await _subscriptionPeriodDao.GetCurrentSubscriptionPeriodAsync(amapId);
    }
}