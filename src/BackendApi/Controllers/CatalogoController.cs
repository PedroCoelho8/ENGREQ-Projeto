using System.Net.Mime;
using BackendApi.Models.Produtos;
using BackendApi.Services;
using Domain.Produtos;
using FluentResults;
using Microsoft.AspNetCore.Mvc;

namespace BackendApi.Controllers;

[ApiController]
[Produces(MediaTypeNames.Application.Json)]
[Consumes(MediaTypeNames.Application.Json)]
[Route("api/catalogo")]
public class CatalogoController(CatalogoService catalogoService) : ControllerBase
{
    private readonly CatalogoService _catalogoService = catalogoService;

    [HttpPost("{catalogoId:guid}/produto")]
    // [Consumes("multipart/form-data")]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> AddProdutoAsync(Guid catalogoId, [FromBody] CreateProdutoRequest AddprodutoRequest, CancellationToken cancellationToken = default)
    {
        Result<Produto> result = await _catalogoService.AddProdutoAsync(catalogoId, AddprodutoRequest, cancellationToken);

        if (result.IsFailed)
        {
            return BadRequest(result.Errors);
        }

        return StatusCode(StatusCodes.Status201Created, result.Value);
    }

    [HttpGet("{catalogoId:guid}/produto/{produtoId:guid}")]
    [ProducesResponseType(typeof(IEnumerable<GetProdutoResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetProdutoAsync(Guid catalogoId, Guid produtoId, CancellationToken cancellationToken = default)
    {
        Result<GetProdutoResponse> produto = await _catalogoService.GetprodutoAsync(catalogoId, produtoId, cancellationToken);
        return Ok(produto);
    }

    [HttpDelete("{catalogoId:guid}/produto/{produtoId:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> RemoveProdutoAsync(Guid catalogoId, Guid produtoId, CancellationToken cancellationToken = default)
    {
        Result result = await _catalogoService.RemoveProdutoAsync(catalogoId, produtoId, cancellationToken);

        if (result.IsFailed)
        {
            return BadRequest(result.Errors);
        }

        return NoContent();
    }
    [HttpGet("{catalogoId:guid}/produtos")]
    [ProducesResponseType(typeof(IEnumerable<GetProdutoResponse>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<GetProdutoResponse>>> GetProdutosAsync(Guid catalogoId, CancellationToken cancellationToken = default)
    {
        Result<List<GetProdutoResponse>> produto = await _catalogoService.GetprodutosAsync(catalogoId, cancellationToken);
        return Ok(produto.Value);
    }

    [HttpPost("{catalogoId:guid}/cabaz")]
    // [Consumes("multipart/form-data")]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]

    public async Task<IActionResult> AddcabazAsync(Guid catalogoId, [FromBody] CreateCabazRequest AddprodutoRequest, [FromQuery] List<Guid> produtosId, CancellationToken cancellationToken = default)
    {
        Result<Cabaz> result = await _catalogoService.AddCabazAsync(catalogoId, AddprodutoRequest, produtosId, cancellationToken);

        if (result.IsFailed)
        {
            return BadRequest(result.Errors);
        }

        return StatusCode(StatusCodes.Status201Created, result.Value);
    }

    [HttpGet("{catalogoId:guid}/cabaz/{cabazId:guid}")]
    [ProducesResponseType(typeof(IEnumerable<GetProdutoResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetcabazAsync(Guid catalogoId, Guid cabazId, CancellationToken cancellationToken = default)
    {
        Result<GetCabazResponse> cabaz = await _catalogoService.GetcabazAsync(catalogoId, cabazId, cancellationToken);
        return Ok(cabaz);
    }

    [HttpDelete("{catalogoId:guid}/cabaz/{cabazId:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> RemovecabazAsync(Guid catalogoId, Guid cabazId, CancellationToken cancellationToken = default)
    {
        Result result = await _catalogoService.RemoveCabazAsync(catalogoId, cabazId, cancellationToken);

        if (result.IsFailed)
        {
            return BadRequest(result.Errors);
        }

        return NoContent();
    }
    [HttpGet("{catalogoId:guid}/cabazes")]
    [ProducesResponseType(typeof(IEnumerable<GetProdutoResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetcabazesAsync(Guid catalogoId, CancellationToken cancellationToken = default)
    {
        Result<List<GetCabazResponse>> produto = await _catalogoService.GetcabazesAsync(catalogoId, cancellationToken);
        return Ok(produto.Value);
    }

    [HttpPost("{catalogoId:guid}/cabaz/{cabazId:guid}/produto/{produtoId:guid}")]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> AddProdutoTocabazAsync(Guid catalogoId, Guid cabazId, Guid produtoId, CancellationToken cancellationToken = default)
    {
        Result<Produto> result = await _catalogoService.AddProdutoToCabazAsync(catalogoId, cabazId, produtoId, cancellationToken);

        if (result.IsFailed)
        {
            return BadRequest(result.Errors);
        }

        return StatusCode(StatusCodes.Status201Created, result.Value);
    }

    [HttpPut("{catalogoId:guid}/produto/{produtoId:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<IActionResult> UpdateProdutoAsync(Guid catalogoId, Guid produtoId, [FromBody] UpdateProdutoRequest updateProdutoRequest, CancellationToken cancellationToken = default)
    {
        Result<GetProdutoResponse> produto = await _catalogoService.UpdateprodutoAsync(catalogoId, produtoId, updateProdutoRequest, cancellationToken);
        return Ok(produto);
    }
}
