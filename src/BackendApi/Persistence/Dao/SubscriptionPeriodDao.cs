using BackendApi.Persistence.Dao.Interfaces;
using Domain.Subscricoes;
using Microsoft.EntityFrameworkCore;

namespace BackendApi.Persistence.Dao;

public class SubscriptionPeriodDao(BackendContext context) : ISubscriptionPeriodDao
{
    private readonly BackendContext _context = context ?? throw new ArgumentNullException(nameof(context));
    
    public async Task<SubscriptionPeriod?> CreatePeriodAsync(SubscriptionPeriod period)
    {
        var result = _context.SubscriptionPeriods.Add(period);
        await _context.SaveChangesAsync();
        return result.Entity;
    }

    public async Task<IEnumerable<SubscriptionPeriod>> GetSubscriptionPeriodsAsync(Guid amapId)
    {
        return await _context.SubscriptionPeriods
            .Where(sp => sp.AmapId == amapId)
            .OrderBy(sp => sp.StartDate).ToListAsync();
    }

    public async Task<SubscriptionPeriod?> GetSubscriptionPeriodByIdAsync(Guid periodId, Guid amapId)
    {
        return await _context.SubscriptionPeriods.FirstOrDefaultAsync(sp => sp.Id == periodId && sp.AmapId == amapId);
    }

    public async Task<SubscriptionPeriod?> GetCurrentSubscriptionPeriodAsync(Guid amapId)
    {
        var today = DateOnly.FromDateTime(DateTime.Today);

        return await _context.SubscriptionPeriods
            .Where(sp => sp.StartDate <= today && sp.EndDate >= today && sp.AmapId == amapId)
            .FirstOrDefaultAsync();
    }
}