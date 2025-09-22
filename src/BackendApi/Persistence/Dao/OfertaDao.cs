using BackendApi.Persistence.Dao.Interfaces;
using Domain.Ofertas;
using Microsoft.EntityFrameworkCore;

namespace BackendApi.Persistence.Dao;

public class OfertaDao(BackendContext context) : IOfertaDao
{
    private readonly BackendContext _context = context ?? throw new ArgumentNullException(nameof(context));

    public async Task<Oferta?> GetOfertaById(Guid ofertaId)
    {
        return await _context.Ofertas
            .Include(o => o.Produtor)
            .Include(o => o.Produtos)
            .ThenInclude(p => p.Produto)
            .Include(o => o.Cabazes)
            .ThenInclude(c => c.Cabaz)
            .ThenInclude(c => c.Produtos)
            .Include(o => o.PeriodoSubscricao)
            .FirstOrDefaultAsync(o => o.Id == ofertaId);
    }

    public async Task<IEnumerable<Oferta>> GetOfertasAsync(Guid amapId)
    {
        var ofertas = await _context.Ofertas
            .Where(o => o.AmapId == amapId)
            .Include(o => o.Produtos)
            .ThenInclude(p => p.Produto)
            .Include(o => o.Cabazes)
            .ThenInclude(c => c.Cabaz)
            .ThenInclude(c => c.Produtos)
            .Include(o => o.Produtor)
            .Include(o => o.PeriodoSubscricao)
            .ToListAsync();
        return ofertas;
    }
    
    public async Task<IEnumerable<Oferta>> GetOfertasByProdutorIdAsync(Guid produtorId)
    {
        var ofertas = await _context.Ofertas
            .Where(o => o.ProdutorId == produtorId)
            .Include(o => o.PeriodoSubscricao)
            .ToListAsync();
        return ofertas;
    }
    
    public async Task<IEnumerable<Oferta>> GetOfertasByProdutorIdAndPeriodoAsync(Guid produtorId, Guid periodoId)
    {
        var ofertas = await _context.Ofertas
            .Where(o => o.ProdutorId == produtorId && o.PeriodoSubscricaoId == periodoId)
            .Include(o => o.PeriodoSubscricao)
            .ToListAsync();
        return ofertas;
    }
    
    public async Task<Oferta?> CreateOfertaAsync(Oferta oferta)
    {
        var result = _context.Ofertas.Add(oferta);
        await _context.SaveChangesAsync();
        return result.Entity;
    }
}