using Domain.Subscricoes;

namespace BackendApi.Services.Interfaces;

public interface ISubscricaoService
{
    Task<Subscricao?> GetSubscricaoById(Guid subscricaoId);
    Task<IEnumerable<Subscricao>> GetSubscricoesAsync(Guid amapId);
    Task<IEnumerable<Subscricao>> GetSubscricoesByOfertaIdAsync(Guid ofertaId);
    Task<IEnumerable<Subscricao>> GetSubscricoesByCoprodutorIdAsync(Guid coprodutorId);
    Task<Subscricao?> CreateSubscricaoAsync(Subscricao subscricao);
}