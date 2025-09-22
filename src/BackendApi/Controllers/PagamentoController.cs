using BackendApi.Services.Interfaces;
using Domain.Pagamentos;
using Microsoft.AspNetCore.Mvc;

namespace BackendApi.Controllers;

[ApiController]
[Route("[controller]")]
public class PagamentoController(IPagamentoService pagamentoService) : ControllerBase
{
    private readonly IPagamentoService _pagamentoService = pagamentoService ?? throw new ArgumentNullException(nameof(pagamentoService));

    private readonly string _aliveFormattedResponse = $"name: 'Pagamento'; machine: '{Environment.MachineName}';";

    [HttpGet("Alive")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public Task<ActionResult<string>> GetAliveFormattedResponse()
    {
        return Task.FromResult<ActionResult<string>>(Ok(_aliveFormattedResponse));
    }
    
    [HttpGet("{coprodutorId}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<IEnumerable<Pagamento>>> GetPagamentos(Guid coprodutorId)
    {
        var pagamentos = await _pagamentoService.GetPagamentosPendentesByCoprodutor(coprodutorId);

        if (!pagamentos.Any())
        {
            return NotFound("No pagamentos found.");
        }

        return Ok(pagamentos);
    }
}