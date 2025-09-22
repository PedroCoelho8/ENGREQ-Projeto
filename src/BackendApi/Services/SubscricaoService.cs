using BackendApi.Persistence.Dao.Interfaces;
using BackendApi.Services.Interfaces;
using Domain.Produtos;
using Domain.Subscricoes;

namespace BackendApi.Services;

public class SubscricaoService(ISubscricaoDao subscricaoDao, IPagamentoService pagamentoService) : ISubscricaoService
{
    private readonly ISubscricaoDao _subscricaoDao = subscricaoDao ?? throw new ArgumentNullException(nameof(subscricaoDao));
    private readonly IPagamentoService _pagamentoService = pagamentoService ?? throw new ArgumentNullException(nameof(pagamentoService));

    public async Task<Subscricao?> GetSubscricaoById(Guid subscricaoId)
    {
        return await _subscricaoDao.GetSubscricaoById(subscricaoId);
    }

    public async Task<IEnumerable<Subscricao>> GetSubscricoesAsync(Guid amapId)
    {
        return await _subscricaoDao.GetSubscricoesAsync(amapId);
    }

    public async Task<IEnumerable<Subscricao>> GetSubscricoesByOfertaIdAsync(Guid ofertaId)
    {
        return await _subscricaoDao.GetSubscricoesByOfertaIdAsync(ofertaId);
    }

    public async Task<IEnumerable<Subscricao>> GetSubscricoesByCoprodutorIdAsync(Guid coprodutorId)
    {
        return await _subscricaoDao.GetSubscricoesByCoprodutorIdAsync(coprodutorId);
    }

    public async Task<Subscricao?> CreateSubscricaoAsync(Subscricao subscricao)
    {
        await SetPagamentos(subscricao);
        subscricao.EstadoSubscricao = EstadoSubscricao.Submetida;
        
        var createdSubscricao = await _subscricaoDao.CreateSubscricaoAsync(subscricao);
        
        return createdSubscricao ?? null;
    }
    
    private async Task<Subscricao> SetPagamentos(Subscricao subscricao)
    {
        var pagamentos = await _pagamentoService.GetPagamentosParaSubscricao(subscricao);
        subscricao.Pagamentos = pagamentos.ToList();
        
        return subscricao;
    }
}