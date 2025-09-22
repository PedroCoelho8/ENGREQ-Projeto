using Microsoft.EntityFrameworkCore;
using Domain.Produtores;
using BackendApi.Services.Interfaces.Repositories;

namespace BackendApi.Persistence.Dao.Repository;

public class ProdutorRepository(BackendContext amapContext) : IProdutorRepository
{
    private readonly BackendContext _context = amapContext;

    public async Task<Produtor?> GetByIdAsync(Guid produtorId, CancellationToken cancellationToken = default)
        => await _context.Produtores
            .Include(p => p.Catalogo)
                .ThenInclude(C => C.Produtos)
            .Include(p => p.Catalogo)
                .ThenInclude(C => C.Cabazes)
            .Include(p => p.Catalogo)
                .ThenInclude(C => C.Cabazes)
                    .ThenInclude(C => C.Produtos)
                .FirstOrDefaultAsync(cancellationToken);

    public async Task<IEnumerable<Produtor>> GetAllAsync()
    {
        return await _context.Produtores
            .Include(p => p.Pagamentos)
            .ToListAsync();
    }
}