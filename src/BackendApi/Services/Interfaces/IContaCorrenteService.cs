using Domain.Co_produtores;

namespace BackendApi.Services.Interfaces;

public interface IContaCorrenteService
{
    Task<IEnumerable<Coprodutor>?> AtualizarContasCorrentes();
}