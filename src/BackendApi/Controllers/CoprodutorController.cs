using BackendApi.Services.Interfaces;
using Domain.Co_produtores;
using Microsoft.AspNetCore.Mvc;

namespace BackendApi.Controllers;

[ApiController]
[Route("[controller]")]
public class CoprodutorController(ICoprodutorService coprodutorService) : ControllerBase
{
    private readonly ICoprodutorService _coprodutorService = coprodutorService ?? throw new ArgumentNullException(nameof(coprodutorService));

    private readonly string _aliveFormattedResponse = $"name: 'Pagamento'; machine: '{Environment.MachineName}';";

    [HttpGet("Alive")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public Task<ActionResult<string>> GetAliveFormattedResponse()
    {
        return Task.FromResult<ActionResult<string>>(Ok(_aliveFormattedResponse));
    }
    
    [HttpGet("Coprodutores")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<Coprodutor>> GetCoprodutoresAsync()
    {
        var coprodutores = await _coprodutorService.GetCoprodutoresAsync();

        if (!coprodutores.Any())
        {
            return NotFound("No Coprodutores found.");
        }

        return Ok(coprodutores);
    }
}