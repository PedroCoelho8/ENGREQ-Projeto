namespace Domain.Pagamentos;

public class Pagamento
{
    public virtual Guid Id { get; set; }
    public virtual Guid SubscricaoId { get; set; }
    public virtual DateOnly DataPagamento { get; set; }
    public virtual Guid RemetenteId { get; set; }
    public virtual string RemetenteIban { get; set; }
    public virtual Guid DestinatarioId { get; set; }
    public virtual string DestinatarioIban { get; set; }
    public virtual double Quantia { get; set; }
    public virtual EstadoPagamento EstadoPagamento { get; set; }
}