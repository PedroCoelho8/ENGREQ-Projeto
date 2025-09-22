using AutoMapper;
using BackendApi.Services.Interfaces;
using Domain.Subscricoes;
using Domain.Subscricoes.Dto;
using Microsoft.AspNetCore.Mvc;

namespace BackendApi.Controllers;

[ApiController]
[Route("[controller]")]
public class SubscricaoController(ISubscricaoService subscricaoService, IMapper mapper) : ControllerBase
{
    private readonly ISubscricaoService _subscricaoService = subscricaoService ?? throw new ArgumentNullException(nameof(subscricaoService));
    private readonly IMapper _mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));

    private readonly string _aliveFormattedResponse = $"name: 'Subscricao'; machine: '{Environment.MachineName}';";

    [HttpGet("Alive")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public Task<ActionResult<string>> GetAliveFormattedResponse()
    {
        return Task.FromResult<ActionResult<string>>(Ok(_aliveFormattedResponse));
    }
    
    [HttpGet("{subscricaoId}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<Subscricao>> GetSubscricaoById(Guid subscricaoId)
    {
        var subscricao = await _subscricaoService.GetSubscricaoById(subscricaoId);

        if (subscricao is null)
        {
            return NotFound("No subscricao found.");
        }

        return Ok(subscricao);
    }
    
    [HttpGet("Subscricoes/amap/{amapId}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<SubscriptionPeriod>> GetSubscricoesAsync(Guid amapId)
    {
        var subscricoes = await _subscricaoService.GetSubscricoesAsync(amapId);

        if (!subscricoes.Any())
        {
            return NotFound("No subscricoes found.");
        }

        return Ok(subscricoes);
    }
    
    [HttpGet("Subscricoes/{ofertaId}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<SubscriptionPeriod>> GetSubscricoesByOfertaIdAsync(Guid ofertaId)
    {
        var subscricoes = await _subscricaoService.GetSubscricoesByOfertaIdAsync(ofertaId);

        if (!subscricoes.Any())
        {
            return NotFound("No subscricoes found.");
        }

        return Ok(subscricoes);
    }
    
    [HttpGet("Subscricoes/Coprodutor/{coprodutorId}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<SubscriptionPeriod>> GetSubscricoesByCoprodutorIdAsync(Guid coprodutorId)
    {
        var subscricoes = await _subscricaoService.GetSubscricoesByCoprodutorIdAsync(coprodutorId);

        if (!subscricoes.Any())
        {
            return NotFound("No subscricoes found.");
        }

        return Ok(subscricoes);
    }
    
    [HttpPost("CreateSubscricao")]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<Subscricao>> CreateSubscricaoAsync([FromBody] CreateSubscricaoDto subscricao)
    {
        var subscricaoEntity = _mapper.Map<Subscricao>(subscricao);
        var createdSubscricao = await _subscricaoService.CreateSubscricaoAsync(subscricaoEntity);

        if (createdSubscricao == null)
        {
            return Conflict("Failed to create the subscricao.");
        }

        return Created("", createdSubscricao);
    }
}