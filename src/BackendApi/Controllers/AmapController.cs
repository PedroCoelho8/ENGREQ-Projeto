using BackendApi.Services.Interfaces;
using Domain.Amaps;
using Microsoft.AspNetCore.Mvc;

namespace BackendApi.Controllers;

[ApiController]
[Route("[controller]")]
public class AmapController(IAmapService amapService) : ControllerBase
{
    private readonly IAmapService _amapService = amapService ?? throw new ArgumentNullException(nameof(amapService));
    
    private readonly string _aliveFormattedResponse = $"name: 'Amap'; machine: '{Environment.MachineName}';";

    [HttpGet("Alive")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public Task<ActionResult<string>> GetAliveFormattedResponse()
    {
        return Task.FromResult<ActionResult<string>>(Ok(_aliveFormattedResponse));
    }
    
    [HttpGet("Amaps")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<Amap>> GetSubscriptionPeriodsAsync()
    {
        var amaps = await _amapService.GetAmapsAsync();

        if (!amaps.Any())
        {
            return NotFound("No amaps found.");
        }

        return Ok(amaps);
    }
}