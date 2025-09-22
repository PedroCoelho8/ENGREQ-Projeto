using Domain.Subscricoes;

namespace BackendApi.Persistence.Dao.Interfaces;

public interface ISubscricaoDao
{
    public Task<Subscricao?> GetSubscricaoById(Guid subscricaoId);
    public Task<IEnumerable<Subscricao>> GetSubscricoesAsync(Guid amapId);
    Task<IEnumerable<Subscricao>> GetSubscricoesByOfertaIdAsync(Guid ofertaId);
    Task<IEnumerable<Subscricao>> GetSubscricoesByCoprodutorIdAsync(Guid coprodutorId);
    public Task<Subscricao?> CreateSubscricaoAsync(Subscricao subscricao);
}