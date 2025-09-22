using AutoMapper;
using BackendApi.Services.Interfaces;
using Domain.Ofertas;
using Domain.Ofertas.Dto;
using Domain.Subscricoes;
using Microsoft.AspNetCore.Mvc;

namespace BackendApi.Controllers;

[ApiController]
[Route("[controller]")]
public class OfertaController(IOfertaService ofertaService, IMapper mapper) : ControllerBase
{
    private readonly IOfertaService _ofertaService = ofertaService ?? throw new ArgumentNullException(nameof(ofertaService));
    private readonly IMapper _mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));

    private readonly string _aliveFormattedResponse = $"name: 'Oferta'; machine: '{Environment.MachineName}';";

    [HttpGet("Alive")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public Task<ActionResult<string>> GetAliveFormattedResponse()
    {
        return Task.FromResult<ActionResult<string>>(Ok(_aliveFormattedResponse));
    }
    
    [HttpGet("Ofertas/{amapId}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<IEnumerable<Oferta>>> GetOfertasAsync(Guid amapId)
    {
        var ofertas = await _ofertaService.GetOfertasAsync(amapId);

        if (!ofertas.Any())
        {
            return NotFound("No ofertas found.");
        }

        return Ok(ofertas);
    }
    
    [HttpGet("{ofertaId}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<Oferta>> GetOfertaByIdAsync(Guid ofertaId)
    {
        var oferta = await _ofertaService.GetOfertaByIdAsync(ofertaId);

        if (oferta is null)
        {
            return NotFound("No ofertas found.");
        }

        return Ok(oferta);
    }
    
    [HttpGet("OfertasProdutor/{produtorId}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<IEnumerable<Oferta>>> GetOfertasByProdutorIdAsync(Guid produtorId)
    {
        var ofertas = await _ofertaService.GetOfertasByProdutorIdAsync(produtorId);

        if (!ofertas.Any())
        {
            return NotFound("No ofertas found.");
        }

        return Ok(ofertas);
    }
    
    [HttpGet("OfertasProdutor/{produtorId}/{periodoId}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<IEnumerable<Oferta>>> GetOfertasByProdutorIdAndPeriodoAsync(Guid produtorId, Guid periodoId)
    {
        var ofertas = await _ofertaService.GetOfertasByProdutorIdAndPeriodoAsync(produtorId, periodoId);

        if (!ofertas.Any())
        {
            return NotFound("No ofertas found.");
        }

        return Ok(ofertas);
    }

    [HttpPost("CreateOferta")]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<Oferta>> CreateOferta([FromBody] CreateOfertaDto oferta)
    {
        var ofertaEntity = _mapper.Map<Oferta>(oferta);
        var createdOferta = await _ofertaService.CreateOfertaAsync(ofertaEntity);

        if (createdOferta == null)
        {
            return Conflict("Failed to create the oferta.");
        }

        return Created("", createdOferta);
    }
}