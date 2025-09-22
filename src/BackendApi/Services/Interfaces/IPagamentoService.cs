using Domain.Pagamentos;
using Domain.Subscricoes;

namespace BackendApi.Services.Interfaces;

public interface IPagamentoService
{
    Task<IEnumerable<Pagamento>> GetPagamentosParaSubscricao(Subscricao subscricao);
    Task<IEnumerable<Pagamento>> GetPagamentosPendentesByCoprodutor(Guid coprodutorId);
}