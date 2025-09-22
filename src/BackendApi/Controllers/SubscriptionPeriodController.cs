using BackendApi.Services.Interfaces;
using Domain.Subscricoes;
using Microsoft.AspNetCore.Mvc;

namespace BackendApi.Controllers;

[ApiController]
[Route("[controller]")]
public class SubscriptionPeriodController(ISubscriptionPeriodService subscriptionPeriodService) : ControllerBase
{
    private readonly ISubscriptionPeriodService _subscriptionPeriodService = subscriptionPeriodService ?? throw new ArgumentNullException(nameof(subscriptionPeriodService));
    private readonly string _aliveFormattedResponse = $"name: 'Period'; machine: '{Environment.MachineName}';";

    [HttpGet("Alive")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public Task<ActionResult<string>> GetAliveFormattedResponse()
    {
        return Task.FromResult<ActionResult<string>>(Ok(_aliveFormattedResponse));
    }
    
    [HttpGet("SubscriptionPeriods/{amapId}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<SubscriptionPeriod>> GetSubscriptionPeriodsAsync(Guid amapId)
    {
        var subscriptionPeriods = await _subscriptionPeriodService.GetSubscriptionPeriodsAsync(amapId);

        if (!subscriptionPeriods.Any())
        {
            return NotFound("No subscription periods found.");
        }

        return Ok(subscriptionPeriods);
    }
    
    [HttpGet("CurrentSubscriptionPeriod/{amapId}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<SubscriptionPeriod>> GetCurrentSubscriptionPeriodAsync(Guid amapId)
    {
        var subscriptionPeriod = await _subscriptionPeriodService.GetCurrentSubscriptionPeriodAsync(amapId);

        if (subscriptionPeriod is null)
        {
            return NotFound("No subscription period currently active.");
        }

        return Ok(subscriptionPeriod);
    }

    [HttpPost("CreateSubscriptionPeriod")]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<SubscriptionPeriod>> CreateSubscriptionPeriodAsync([FromBody] SubscriptionPeriod period)
    {
        var createdPeriod = await _subscriptionPeriodService.CreateSubscriptionPeriodAsync(period);

        if (createdPeriod == null)
        {
            return Conflict("Failed to create the period.");
        }

        return Created("", createdPeriod);
    }
}