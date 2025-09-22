using BackendApi.Persistence.Dao.Interfaces;
using Domain.Pagamentos;
using Microsoft.EntityFrameworkCore;

namespace BackendApi.Persistence.Dao;

public class PagamentoDao(BackendContext context) : IPagamentoDao
{
    private readonly BackendContext _context = context ?? throw new ArgumentNullException(nameof(context));
    
    public async Task<IEnumerable<Pagamento>> GetPagamentosPendentesByCoprodutor(Guid coprodutorId)
    {
        return await _context.Pagamentos.Where(p => p.RemetenteId == coprodutorId).ToListAsync();
    }
}