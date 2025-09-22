using AutoMapper;
using BackendApi.Services.Interfaces;
using Domain.Entregas;
using Domain.Entregas.Dto;
using Domain.Subscricoes;
using Microsoft.AspNetCore.Mvc;

namespace BackendApi.Controllers;

[ApiController]
[Route("[controller]")]
public class EntregaController(IEntregaService entregaService, IMapper mapper) : ControllerBase
{
    private readonly IEntregaService _entregaService = entregaService ?? throw new ArgumentNullException(nameof(entregaService));
    private readonly IMapper _mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));

    private readonly string _aliveFormattedResponse = $"name: 'Entrega'; machine: '{Environment.MachineName}';";
    
    [HttpGet("Alive")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public Task<ActionResult<string>> GetAliveFormattedResponse()
    {
        return Task.FromResult<ActionResult<string>>(Ok(_aliveFormattedResponse));
    }
    
    [HttpGet("Entregas")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<IEnumerable<Entrega>>> GetEntregasAsync()
    {
        var entregas = await _entregaService.GetEntregasAsync();

        if (!entregas.Any())
        {
            return NotFound("No entregas found.");
        }

        return Ok(entregas);
    }
    
    [HttpGet("Entregas/{data}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<IEnumerable<Entrega>>> GetEntregasByDataAsync(DateOnly data)
    {
        var entregas = await _entregaService.GetEntregasByDataAsync(data);

        if (!entregas.Any())
        {
            return NotFound("No entregas found.");
        }

        return Ok(entregas);
    }
    
    [HttpPut("UpdateEntrega")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<Entrega>> UpdateProdutosQuantidadesEntregaAsync([FromBody] UpdateEntregaDto entrega)
    {
        var entregaEntity = _mapper.Map<Entrega>(entrega);
        var updatedEntrega = await _entregaService.UpdateProdutosQuantidadesEntrega(entregaEntity);

        if (updatedEntrega == null)
        {
            return NotFound("Failed to update the entrega because it was not found.");
        }

        return Created("", updatedEntrega);
    }
}