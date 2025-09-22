namespace Domain.ContaCorrentes;

public class ContaCorrente
{
    public Guid Id { get; set; }
    public Guid CoprodutorId { get; set; }
    public double Saldo { get; set; }
    public Guid AmapId { get; set; }
}