using System.Net.Mime;
using Application.Models.Catalogo;
using BackendApi.Models.Oferta;
using BackendApi.Models.Produtos;
using BackendApi.Services;
using Domain.Ofertas;
using Domain.Produtores;
using FluentResults;
using Microsoft.AspNetCore.Mvc;

namespace BackendApi.Controllers;

[ApiController]
[Produces(MediaTypeNames.Application.Json)]
[Consumes(MediaTypeNames.Application.Json)]
[Route("api/produtor")]
public class ProdutorController : ControllerBase
{
    private readonly ProdutorService _produtorService;

    public ProdutorController(ProdutorService produtoService)
    {
        _produtorService = produtoService;
    }
    
    [HttpGet("Produtores")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<Produtor>> GetProdutoresAsync()
    {
        var produtores = await _produtorService.GetAllAsync();

        if (!produtores.Any())
        {
            return NotFound("No produtores found.");
        }

        return Ok(produtores);
    }

    [HttpGet("{produtorId:guid}/catalogo")]
    [ProducesResponseType(typeof(IEnumerable<GetProdutoResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetCatalogoAsync(Guid produtorId, CancellationToken cancellationToken = default)
    {
        Result<IReadOnlyCollection<GetCatalogoResponse>> catalogo = await _produtorService.GetCatalogoAsync(produtorId, cancellationToken);
        return Ok(catalogo.Value.FirstOrDefault());
    }

    // [HttpPost("{produtorId:guid}/Ofertas")]
    // [ProducesResponseType(StatusCodes.Status201Created)]
    // [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    // [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    // [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    // [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    // public async Task<IActionResult> CreateOfertaAsync(Guid produtorId, CreateOfertaRequest createOfertaRequest, CancellationToken cancellationToken = default)
    // {
    //     Result<Oferta> oferta = await _produtorService.CreateOfertaAsync(produtorId, createOfertaRequest, cancellationToken);
    //
    //     if (oferta.IsFailed)
    //     {
    //         return BadRequest(oferta.Errors);
    //     }
    //
    //     return Ok(oferta);
    // }
}
