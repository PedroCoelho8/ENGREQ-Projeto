using Domain.Subscricoes;

namespace BackendApi.Persistence.Dao.Interfaces;

public interface ISubscriptionPeriodDao
{
    public Task<SubscriptionPeriod?> CreatePeriodAsync(SubscriptionPeriod period);
    public Task<IEnumerable<SubscriptionPeriod>> GetSubscriptionPeriodsAsync(Guid amapId);
    public Task<SubscriptionPeriod?> GetSubscriptionPeriodByIdAsync(Guid periodId, Guid amapId);
    Task<SubscriptionPeriod?> GetCurrentSubscriptionPeriodAsync(Guid amapId);
}