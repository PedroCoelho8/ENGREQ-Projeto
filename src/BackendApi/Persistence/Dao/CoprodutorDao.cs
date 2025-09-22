using BackendApi.Persistence.Dao.Interfaces;
using Domain.Co_produtores;
using Microsoft.EntityFrameworkCore;

namespace BackendApi.Persistence.Dao;

public class CoprodutorDao(BackendContext context) : ICoprodutorDao
{
    private readonly BackendContext _context = context ?? throw new ArgumentNullException(nameof(context));
    
    public async Task<Coprodutor?> GetCoprodutorById(Guid coprodutorId)
    {
        return await _context.Coprodutores
            .Include(c => c.ContaCorrente)
            .Include(c => c.Pagamentos)
            .FirstOrDefaultAsync(o => o.Id == coprodutorId);
    }

    public async Task<IEnumerable<Coprodutor>> GetCoprodutoresAsync()
    {
        return await _context.Coprodutores
            .Include(cp => cp.Pagamentos)
            .Include(cp => cp.ContaCorrente)
            .ToListAsync();
    }
    
    public async Task<IEnumerable<Coprodutor>?> UpdateCoprodutores(IEnumerable<Coprodutor> coprodutores)
    {
        await using var transaction = await _context.Database.BeginTransactionAsync();
        try
        {
            var updatedCoprodutores = new List<Coprodutor>();

            foreach (var coprodutor in coprodutores)
            {
                var existingCoProdutor = await _context.Coprodutores
                    .FirstOrDefaultAsync(cp => cp.Id == coprodutor.Id);

                if (existingCoProdutor == null)
                {
                    return null;
                }

                existingCoProdutor.ContaCorrente = coprodutor.ContaCorrente;

                await _context.SaveChangesAsync();

                updatedCoprodutores.Add(existingCoProdutor);
            }

            await transaction.CommitAsync();

            return updatedCoprodutores;
        }
        catch (Exception)
        {
            await transaction.RollbackAsync();
            throw;
        }
    }
}