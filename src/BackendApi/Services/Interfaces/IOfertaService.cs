using Domain.Ofertas;

namespace BackendApi.Services.Interfaces;

public interface IOfertaService
{
    Task<Oferta?> GetOfertaByIdAsync(Guid ofertaId);
    Task<IEnumerable<Oferta>> GetOfertasAsync(Guid amapId);
    Task<IEnumerable<Oferta>> GetOfertasByProdutorIdAsync(Guid produtorId);
    Task<IEnumerable<Oferta>> GetOfertasByProdutorIdAndPeriodoAsync(Guid produtorId, Guid periodoId);
    Task<Oferta?> CreateOfertaAsync(Oferta oferta);
}