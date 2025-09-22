using BackendApi.Services.Interfaces;
using Domain.Co_produtores;
using Microsoft.AspNetCore.Mvc;

namespace BackendApi.Controllers;

[ApiController]
[Route("[controller]")]
public class ContaCorrenteController(IContaCorrenteService contaCorrenteService) : ControllerBase
{
    private readonly IContaCorrenteService _contaCorrenteService = contaCorrenteService ?? throw new ArgumentNullException(nameof(contaCorrenteService));
    
    private readonly string _aliveFormattedResponse = $"name: 'ContaCorrente'; machine: '{Environment.MachineName}';";

    [HttpGet("Alive")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public Task<ActionResult<string>> GetAliveFormattedResponse()
    {
        return Task.FromResult<ActionResult<string>>(Ok(_aliveFormattedResponse));
    }
    
    [HttpPut("AtualizarContasCorrentes")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<IEnumerable<Coprodutor>>> UpdateContasCorrentesAsync()
    {
        var updatedCoprodutores = await _contaCorrenteService.AtualizarContasCorrentes();

        if (updatedCoprodutores == null)
        {
            return NotFound("Failed to update the contas correntes because one of the Co-produtores was not found.");
        }

        return Created("", updatedCoprodutores);
    }
}