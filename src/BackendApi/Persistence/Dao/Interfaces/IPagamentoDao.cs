using Domain.Pagamentos;

namespace BackendApi.Persistence.Dao.Interfaces;

public interface IPagamentoDao
{
    Task<IEnumerable<Pagamento>> GetPagamentosPendentesByCoprodutor(Guid coprodutorId);
}