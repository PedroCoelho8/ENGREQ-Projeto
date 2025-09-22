using BackendApi.Persistence.Dao.Interfaces;
using BackendApi.Services.Interfaces;
using Domain.Co_produtores;
using Domain.Entregas;
using Domain.Ofertas;
using Domain.Pagamentos;
using Domain.Produtos;
using Domain.Subscricoes;

namespace BackendApi.Services;

public class PagamentoService(
    ISubscriptionPeriodService subscriptionPeriodService,
    IOfertaService ofertaService,
    ICoprodutorService coprodutorService,
    IPagamentoDao pagamentoDao,
    ProdutorService produtorService
    ) : IPagamentoService
{
    private readonly ISubscriptionPeriodService _subscriptionPeriodService = subscriptionPeriodService ?? throw new ArgumentNullException(nameof(subscriptionPeriodService));
    private readonly IOfertaService _ofertaService = ofertaService ?? throw new ArgumentNullException(nameof(ofertaService));
    private readonly ICoprodutorService _coprodutorService = coprodutorService ?? throw new ArgumentNullException(nameof(coprodutorService));
    private readonly IPagamentoDao _pagamentoDao = pagamentoDao ?? throw new ArgumentNullException(nameof(pagamentoDao));
    private readonly ProdutorService _produtorService = produtorService ?? throw new ArgumentNullException(nameof(produtorService));

    public async Task<IEnumerable<Pagamento>> GetPagamentosParaSubscricao(Subscricao subscricao)
    {
        var subscriptionPeriod = await _subscriptionPeriodService.GetSubscriptionPeriodByIdAsync(subscricao.SubscriptionPeriodId, subscricao.AmapId);
        var oferta = await _ofertaService.GetOfertaByIdAsync(subscricao.IdOferta);
        var coProdutor = await _coprodutorService.GetCoprodutorByIdAsync(subscricao.IdCoprodutor);
        
        if (subscriptionPeriod is null || oferta is null || coProdutor is null)
        {
            return null;
        }

        var quantiaTotal = GetQuantiaTotal(subscricao.Entregas, oferta);
        
        switch (subscricao.FormaFracionamento)
        {
            case FormaFracionamento.mensal:
                return GetPagamentosMensais(subscricao, subscriptionPeriod, quantiaTotal, oferta, coProdutor);
            case FormaFracionamento.trimestral:
                return GetPagamentosTrimestrais(subscricao, subscriptionPeriod, quantiaTotal, oferta, coProdutor);
            default:
                return null;
        }
    }

    public async Task<IEnumerable<Pagamento>> GetPagamentosPendentesByCoprodutor(Guid coprodutorId)
    {
        return await _pagamentoDao.GetPagamentosPendentesByCoprodutor(coprodutorId);
    }

    private IEnumerable<Pagamento> GetPagamentosMensais(
        Subscricao subscricao, SubscriptionPeriod subscriptionPeriod,
        double quantiaTotal, Oferta oferta,
        Coprodutor coprodutor)
    {
        var pagamentos = new List<Pagamento>();
        var pagamentosDates = GetFirstDaysOfMonths(subscriptionPeriod.StartDate, subscriptionPeriod.EndDate).ToList();

        var quantia = Math.Round(quantiaTotal / pagamentosDates.Count,2);
        
        foreach (var date in pagamentosDates)
        {
            pagamentos.Add(new Pagamento
            {
                Id = Guid.NewGuid(),
                SubscricaoId = subscricao.Id,
                DataPagamento = date,
                RemetenteId = subscricao.IdCoprodutor,
                RemetenteIban = coprodutor.IBAN,
                DestinatarioId = oferta.ProdutorId,
                DestinatarioIban = oferta.Produtor.IBAN,
                Quantia = quantia,
                EstadoPagamento = EstadoPagamento.Pendente
            });
        }

        return pagamentos;
    }
    
    private IEnumerable<Pagamento> GetPagamentosTrimestrais(
        Subscricao subscricao, SubscriptionPeriod subscriptionPeriod,
        double quantiaTotal, Oferta oferta,
        Coprodutor coprodutor)
    {
        var pagamentos = new List<Pagamento>();
        var pagamentosDates = GetFirstDaysOfTrimesters(subscriptionPeriod.StartDate, subscriptionPeriod.EndDate).ToList();

        var quantia = quantiaTotal / pagamentosDates.Count;
        
        foreach (var date in pagamentosDates)
        {
            pagamentos.Add(new Pagamento
            {
                Id = Guid.NewGuid(),
                SubscricaoId = subscricao.Id,
                DataPagamento = date,
                RemetenteId = subscricao.IdCoprodutor,
                RemetenteIban = coprodutor.IBAN,
                DestinatarioId = oferta.ProdutorId,
                DestinatarioIban = oferta.Produtor.IBAN,
                Quantia = quantia,
                EstadoPagamento = EstadoPagamento.Pendente
            });
        }

        return pagamentos;
    }

    private IEnumerable<DateOnly> GetFirstDaysOfMonths(DateOnly startDate, DateOnly endDate)
    {
        var currentDate = new DateOnly(startDate.Year, startDate.Month, 1);

        while (currentDate <= endDate)
        {
            yield return currentDate;
            currentDate = currentDate.AddMonths(1);
        }
    }
    
    public IEnumerable<DateOnly> GetFirstDaysOfTrimesters(DateOnly startDate, DateOnly endDate)
    {
        var currentDate = GetFirstTrimesterStart(startDate);

        while (currentDate <= endDate)
        {
            yield return currentDate;
            currentDate = currentDate.AddMonths(3);
        }
    }

    private DateOnly GetFirstTrimesterStart(DateOnly date)
    {
        var trimesterStartMonth = (date.Month - 1) / 3 * 3 + 1;
        return new DateOnly(date.Year, trimesterStartMonth, 1);
    }
    
    private double GetQuantiaTotal(List<Entrega> entregas, Oferta oferta)
    {
        var quantia = 0.0;
        var produtosQuantidades = entregas.SelectMany(e => e.ProdutosQuantidades);
        
        foreach (var produtoQuantidade in produtosQuantidades)
        {
            
            if (oferta.TipoOferta is TipoOferta.Produtos)
            {
                var produto = oferta.Produtos.FirstOrDefault(p => p.ProdutoId == produtoQuantidade.ProdutoId);
                if (produto is null)
                {
                    throw new ArgumentException("ProductId does not exist in the selected offer");
                }
                quantia += (double)produto.Produto.Preco * produtoQuantidade.Quantidade;
            }
            else
            {
                var produto = oferta.Cabazes.FirstOrDefault()!.Cabaz.Produtos.FirstOrDefault(p => p.Id == produtoQuantidade.ProdutoId);
                if (produto is null)
                {
                    throw new ArgumentException("ProductId does not exist in the selected offer");
                }
                quantia += (double)produto.Preco * produtoQuantidade.Quantidade;
            }
        }
        
        return quantia;
    }
}