using BackendApi.Persistence;
using Domain.Subscricoes;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

namespace BackendApi.Services.Validators;

public class SubscriptionPeriodValidator : AbstractValidator<SubscriptionPeriod>
{
    private readonly BackendContext _context;

    public SubscriptionPeriodValidator(BackendContext context)
    {
        _context = context;

        RuleFor(p => p)
            .MustAsync((period, cancellationToken) =>
                IsPeriodOverlappingAsync(period.StartDate, period.EndDate))
            .WithMessage("The period overlaps with an existing period.");

        RuleFor(p => p)
            .MustAsync((period, cancellationToken) =>
                AreDeliveryDatesUnique(period.DeliveryDates))
            .WithMessage("There are duplicate delivery dates.");
        
        RuleFor(p => p.StartDate)
            .GreaterThanOrEqualTo(DateOnly.FromDateTime(DateTime.Now))
            .WithMessage("Start date cannot be in the past.");

        RuleFor(p => p.EndDate)
            .GreaterThanOrEqualTo(p => p.StartDate)
            .WithMessage("End date must be greater than or equal to the start date.")
            .GreaterThanOrEqualTo(DateOnly.FromDateTime(DateTime.Now))
            .WithMessage("End date cannot be in the past.");
    }

    private async Task<bool> IsPeriodOverlappingAsync(DateOnly startDate, DateOnly endDate)
    {
        var isOverlapping = await _context.SubscriptionPeriods
            .AnyAsync(p =>
                           (startDate >= p.StartDate && startDate <= p.EndDate) ||
                            (endDate >= p.StartDate && endDate <= p.EndDate) ||
                            (startDate <= p.StartDate && endDate >= p.EndDate));

        return !isOverlapping;
    }
    
    private Task<bool> AreDeliveryDatesUnique(List<DateOnly> deliveryDatesToUpdate)
    {
        return Task.FromResult(deliveryDatesToUpdate.Count == deliveryDatesToUpdate.Distinct().Count());
    }
}