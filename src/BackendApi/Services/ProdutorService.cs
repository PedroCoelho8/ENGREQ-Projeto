using BackendApi.Services.Interfaces.Repositories;
using Application.Models.Catalogo;
using Domain.Produtores;
using Domain.Produtores.Constants.Errors;
using FluentResults;
using BackendApi.Models.Produtos;
using Domain.Ofertas;
using BackendApi.Models.Oferta;
using Domain.Subscricoes;
using BackendApi.Services.Interfaces.UnitOfWork;
using BackendApi.Persistence.Dao.Interfaces;
using Domain.Ofertas.Errors;
using Domain.Subscricoes.Errors;

namespace BackendApi.Services;

public class ProdutorService(IProdutorRepository produtorRepository, ISubscriptionPeriodDao subscriptionRepository, IUnitOfWork unitOfWork)
{
    private readonly IProdutorRepository _ProdutorRepository = produtorRepository;
    private readonly ISubscriptionPeriodDao _subscriptionPeriodRepository = subscriptionRepository;
    readonly IUnitOfWork _unitOfWork = unitOfWork;

    public async Task<Result<IReadOnlyCollection<GetCatalogoResponse>>> GetCatalogoAsync(Guid prdoutorId,
    CancellationToken cancellationToken = default)
    {
        Produtor? produtor = await _ProdutorRepository.GetByIdAsync(prdoutorId, cancellationToken: cancellationToken);
        if (produtor is null)
        {
            return Result.Fail(ProdutorErrors.ProdutorNaoExiste);
        }

        var catalogoResponses = new List<GetCatalogoResponse>
        {
            new GetCatalogoResponse(
                produtor.Catalogo.Id,
                produtor.Catalogo.Produtos.Select(p =>
                    new GetProdutoResponse(
                        p.Id,
                        p.Nome,
                        p.Descricao,
                        p.Preco,
                        p.UnidadeMedida,
                        p.Fotografia))
                    .ToList(),
                produtor.Catalogo.Cabazes.Select(c =>
                    new GetCabazResponse(
                        c.Id,
                        c.Nome,
                        c.Descricao,
                        c.Preco,
                        c.UnidadeMedida,
                        c.Produtos.Select(p =>
                            new GetProdutoResponse(
                                p.Id,
                                p.Nome,
                                p.Descricao,
                                p.Preco,
                                p.UnidadeMedida,
                                p.Fotografia))
                                .ToList(),
                        c.Fotografia
                    )).ToList())
        };
        return Result.Ok<IReadOnlyCollection<GetCatalogoResponse>>(catalogoResponses);
    }

   //  public async Task<Result<Oferta>> CreateOfertaAsync(Guid prdoutorId,
   // CreateOfertaRequest ofertaRequest,
   // CancellationToken cancellationToken = default)
   //  {
    //     Produtor? produtor = await _ProdutorRepository.GetByIdAsync(prdoutorId, cancellationToken: cancellationToken);
    //     if (produtor is null)
    //     {
    //         return Result.Fail(ProdutorErrors.ProdutorNaoExiste);
    //     }
    //
    //     IEnumerable<SubscriptionPeriod> periodosSubscricoes = await _subscriptionPeriodRepository.GetSubscriptionPeriodsAsync();
    //
    //     SubscriptionPeriod? periodoSubscricao = periodosSubscricoes.FirstOrDefault(p => ofertaRequest.DatasEntrega.All(d => p.DeliveryDates.Contains(d)));
    //
    //     if (periodoSubscricao is null)
    //     {
    //         return Result.Fail(PeriodoSubscricaoErrors.PeriodoSubscricaoNaoExiste);
    //     }
    //
    //     var produtosOfertaResults = ofertaRequest.CreateProdutoOfertaRequests.Select(produtoRequest =>
    //     {
    //         var produtoDoCatalogo = produtor.Catalogo.Produtos.FirstOrDefault(p => p.Id == produtoRequest.Id);
    //         if (produtoDoCatalogo == null)
    //         {
    //             return Result.Fail<ProdutoOfertaTeste>(OfertaErrors.ProdutoNaoExiste);
    //         }
    //
    //         return ProdutoOfertaTeste.Create(
    //             produtoDoCatalogo.Nome,
    //             produtoDoCatalogo.Descricao,
    //             produtoDoCatalogo.Fotografia,
    //             produtoDoCatalogo.Preco,
    //             produtoDoCatalogo.UnidadeMedida,
    //             produtoRequest.DatasEntrega
    //         );
    //     })
    //     .ToList();
    //
    //     var erros = produtosOfertaResults.Where(r => r.IsFailed).SelectMany(r => r.Errors).ToList();
    //     if (erros.Count > 0)
    //     {
    //         return Result.Fail(erros);
    //     }
    //
    //     var produtosOferta = produtosOfertaResults.Select(r => r.Value).ToList();
    //
    //
    //
    //     var cabazesOfertaResults = ofertaRequest.CreateCabazOfertaRequests.Select(cabazRequest =>
    //     {
    //         var cabazDoCatalogo = produtor.Catalogo.Cabazes.FirstOrDefault(p => p.Id == cabazRequest.Id);
    //         if (cabazDoCatalogo == null)
    //         {
    //             return Result.Fail<CabazOfertaTeste>(OfertaErrors.ProdutoNaoExiste);
    //         }
    //
    //         return CabazOfertaTeste.Create(
    //             cabazDoCatalogo.Nome,
    //             cabazDoCatalogo.Descricao,
    //             cabazDoCatalogo.Fotografia,
    //             cabazDoCatalogo.Preco,
    //             cabazDoCatalogo.UnidadeMedida,
    //             cabazDoCatalogo.Produtos,
    //             cabazRequest.DatasEntrega
    //         );
    //     })
    //     .ToList();
    //
    //     erros = cabazesOfertaResults.Where(r => r.IsFailed).SelectMany(r => r.Errors).ToList();
    //     if (erros.Count > 0)
    //     {
    //         return Result.Fail(erros);
    //     }
    //
    //     var cabazesOferta = cabazesOfertaResults.Select(r => r.Value).ToList();
    //
    //     Result<Oferta> ofertaResult = Oferta.Create(produtosOferta,
    //     cabazesOferta,
    //     ofertaRequest.DatasEntrega,
    //     ofertaRequest.FormaPagamento,
    //     ofertaRequest.FormaFracionamentos,
    //     periodoSubscricao,
    //     prdoutorId);
    //
    //     if (ofertaResult.IsFailed)
    //     {
    //         return Result.Fail(ofertaResult.Errors);
    //     }
    //
    //     produtor.CreateOferta(ofertaResult.Value);
    //
    //     await _unitOfWork.SaveChangesAsync();
    //
    //     return Result.Ok(ofertaResult.Value);
    // }

    public async Task<IEnumerable<Produtor>> GetAllAsync()
    {
        return await _ProdutorRepository.GetAllAsync();
    }
    
    public async Task<Produtor?> GetByIdAsync(Guid produtorId)
    {
        return await _ProdutorRepository.GetByIdAsync(produtorId, CancellationToken.None);
    }
}