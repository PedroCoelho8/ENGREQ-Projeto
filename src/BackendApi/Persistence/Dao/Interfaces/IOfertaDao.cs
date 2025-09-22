using Domain.Ofertas;

namespace BackendApi.Persistence.Dao.Interfaces;

public interface IOfertaDao
{
    Task<Oferta?> GetOfertaById(Guid ofertaId);
    Task<IEnumerable<Oferta>> GetOfertasAsync(Guid amapId);
    Task<IEnumerable<Oferta>> GetOfertasByProdutorIdAsync(Guid produtorId);
    Task<IEnumerable<Oferta>> GetOfertasByProdutorIdAndPeriodoAsync(Guid produtorId, Guid periodoId);
    Task<Oferta?> CreateOfertaAsync(Oferta oferta);
}