using BackendApi.Persistence.Dao.Interfaces;
using BackendApi.Services.Interfaces;
using Domain.Ofertas;

namespace BackendApi.Services;

public class OfertaService(IOfertaDao ofertaDao) : IOfertaService
{
    private readonly IOfertaDao _ofertaDao = ofertaDao ?? throw new ArgumentNullException(nameof(ofertaDao));
    
    public async Task<Oferta?> GetOfertaByIdAsync(Guid ofertaId)
    {
        return await _ofertaDao.GetOfertaById(ofertaId);
    }

    public async Task<IEnumerable<Oferta>> GetOfertasAsync(Guid amapId)
    {
        return await _ofertaDao.GetOfertasAsync(amapId);
    }

    public async Task<IEnumerable<Oferta>> GetOfertasByProdutorIdAsync(Guid produtorId)
    {
        return await _ofertaDao.GetOfertasByProdutorIdAsync(produtorId);
    }

    public async Task<IEnumerable<Oferta>> GetOfertasByProdutorIdAndPeriodoAsync(Guid produtorId, Guid periodoId)
    {
        return await _ofertaDao.GetOfertasByProdutorIdAndPeriodoAsync(produtorId, periodoId);
    }
    
    public async Task<Oferta?> CreateOfertaAsync(Oferta oferta)
    {
        var createdOferta = await _ofertaDao.CreateOfertaAsync(oferta);
        
        return createdOferta ?? null;
    }
}