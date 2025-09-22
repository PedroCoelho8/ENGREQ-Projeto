using Domain.Subscricoes;

namespace BackendApi.Services.Interfaces;

public interface ISubscriptionPeriodService
{
    Task<SubscriptionPeriod?> CreateSubscriptionPeriodAsync(SubscriptionPeriod period);
    Task<IEnumerable<SubscriptionPeriod>> GetSubscriptionPeriodsAsync(Guid amapId);
    Task<SubscriptionPeriod?> GetSubscriptionPeriodByIdAsync(Guid periodId, Guid amapId);
    Task<SubscriptionPeriod?> GetCurrentSubscriptionPeriodAsync(Guid amapId);
}