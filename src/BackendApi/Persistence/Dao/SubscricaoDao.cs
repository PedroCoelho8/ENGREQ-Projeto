using BackendApi.Persistence.Dao.Interfaces;
using Domain.Subscricoes;
using Microsoft.EntityFrameworkCore;

namespace BackendApi.Persistence.Dao;

public class SubscricaoDao(BackendContext context) : ISubscricaoDao
{
    private readonly BackendContext _context = context ?? throw new ArgumentNullException(nameof(context));

    public async Task<Subscricao?> GetSubscricaoById(Guid subscricaoId)
    {
        return await _context.Subscricoes
            .Include(s => s.Coprodutor)
            .FirstOrDefaultAsync(s => s.Id == subscricaoId);
    }

    public async Task<IEnumerable<Subscricao>> GetSubscricoesAsync(Guid amapId)
    {
        return await _context.Subscricoes
            .Where(s => s.AmapId == amapId)
            .Include(s => s.Pagamentos)
            .Include(s => s.Entregas)
            .ThenInclude(e => e.ProdutosQuantidades)
            .ThenInclude(pq => pq.Produto)
            .ToListAsync();
    }
    
    public async Task<IEnumerable<Subscricao>> GetSubscricoesByOfertaIdAsync(Guid ofertaId)
    {
        return await _context.Subscricoes
            .Where(s => s.IdOferta == ofertaId)
            .Include(s => s.Entregas)
            .ThenInclude(e => e.ProdutosQuantidades)
            .ThenInclude(pq => pq.Produto)
            .Include(s => s.Coprodutor)
            .ToListAsync();
    }
    
    public async Task<IEnumerable<Subscricao>> GetSubscricoesByCoprodutorIdAsync(Guid coprodutorId)
    {
        return await _context.Subscricoes
            .Where(s => s.IdCoprodutor == coprodutorId)
            .Include(s => s.Pagamentos)
            .Include(s => s.Entregas)
            .ThenInclude(e => e.ProdutosQuantidades)
            .ThenInclude(pq => pq.Produto)
            .ToListAsync();
    }
    
    public async Task<Subscricao?> CreateSubscricaoAsync(Subscricao subscricao)
    {
        var result = _context.Subscricoes.Add(subscricao);
        await _context.SaveChangesAsync();
        return result.Entity;
    }
}