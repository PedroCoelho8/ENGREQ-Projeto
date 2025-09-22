using Domain.Pagamentos;
using Domain.ContaCorrentes;

namespace Domain.Co_produtores;

public class Coprodutor
{
    public Guid Id { get; private set; } = Guid.NewGuid();
    public string Nome { get; init; }
    public string Email { get; init; }
    public string IBAN { get; init; }
    public required string NumeroTelefone { get; init; }
    public ContaCorrente ContaCorrente { get; set; }
    public List<Pagamento> Pagamentos { get; init; }
    public Guid AmapId { get; set; }
}