namespace Domain.Subscricoes;

public record SubscriptionPeriod
{
    public virtual Guid Id { get; init; }
    public virtual DateOnly StartDate { get; init; }
    public virtual DateOnly EndDate { get; init; }
    public required virtual List<DateOnly> DeliveryDates { get; init; }
    public Guid AmapId { get; set; }
}