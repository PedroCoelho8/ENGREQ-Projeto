using BackendApi.Services.Interfaces;
using Domain.Co_produtores;
using Domain.Entregas;
using Domain.Pagamentos;
using Domain.Subscricoes;

namespace BackendApi.Services;

public class ContaCorrenteService(ICoprodutorService coprodutorService, ISubscricaoService subscricaoService) : IContaCorrenteService
{
    private readonly ICoprodutorService _coprodutorService = coprodutorService ?? throw new ArgumentNullException(nameof(coprodutorService));
    private readonly ISubscricaoService _subscricaoService = subscricaoService ?? throw new ArgumentNullException(nameof(subscricaoService));
    
    public async Task<IEnumerable<Coprodutor>?> AtualizarContasCorrentes()
    {
        var coprodutores = await _coprodutorService.GetCoprodutoresAsync();

        foreach (var coprodutor in coprodutores)
        {
            var subscricoes = await _subscricaoService.GetSubscricoesByCoprodutorIdAsync(coprodutor.Id);

            if (!subscricoes.Any())
            {
                continue;
            }

            var saldo = GetSaldoDeContaCorrente(subscricoes);
            coprodutor.ContaCorrente.Saldo = saldo;
        }

        return await _coprodutorService.UpdateCoprodutores(coprodutores);
    }

    private double GetSaldoDeContaCorrente(IEnumerable<Subscricao> subscricoes)
    {
        //Avoid multiple enumeration
        var subscricoesList = subscricoes.ToList();
        
        var valorEmDivida = GetValorEmDivida(subscricoesList);
        var valorPago = GetValorPago(subscricoesList);
        
        return valorPago - valorEmDivida;
    }

    private double GetValorEmDivida(IEnumerable<Subscricao> subscricoes)
    {
        var valor = 0.0;
        
        foreach (var subscricao in subscricoes)
        {
            var entregasFinalizadas = subscricao.Entregas.Where(e => e.EstadoEntrega == EstadoEntrega.Finalizada);
            foreach (var entrega in entregasFinalizadas)
            {
                foreach (var produtoQuantidade in entrega.ProdutosQuantidades)
                {
                    valor += (double)(produtoQuantidade.Quantidade * produtoQuantidade.Produto.Preco);
                }
            }
        }
        
        return valor;
    }

    private double GetValorPago(IEnumerable<Subscricao> subscricoes)
    {
        var valor = 0.0;

        foreach (var subscricao in subscricoes)
        {
            var pagamentosFinalizados = subscricao.Pagamentos.Where(p => p.EstadoPagamento == EstadoPagamento.Finalizado);
            foreach (var pagamento in pagamentosFinalizados)
            {
                valor += pagamento.Quantia;
            }
        }

        return valor;
    }
}