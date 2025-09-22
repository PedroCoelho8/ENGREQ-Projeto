using BackendApi.Services;
using Domain.Notificacoes;
using Domain.Co_produtores;
using Domain.Subscricoes;
using Microsoft.AspNetCore.Mvc;

namespace BackendApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class NotificacaoController : ControllerBase
{
    private readonly INotificacaoService _notificacaoService;

    public NotificacaoController(INotificacaoService notificacaoService)
    {
        _notificacaoService = notificacaoService;
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] Notificacao notificacao)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }
    
        // Salvar a notificação
        await _notificacaoService.AddNotificationAsync(notificacao);
        return Ok();
    }


    [HttpGet]
    public async Task<IActionResult> GetAllNotifications()
    {
        var notifications = await _notificacaoService.GetAllNotificationsAsync();
        return Ok(notifications);
    }

    [HttpGet("coprodutor/{coprodutorId}")]
    public async Task<ActionResult<IEnumerable<Notificacao>>> GetNotificationsByCoprodutorId(Guid coprodutorId)
    {
        var notificacoes = await _notificacaoService.GetNotificationsByCoprodutorIdAsync(coprodutorId);
        return Ok(notificacoes);
    }

    [HttpGet("subscricao/{subscriptionPeriodId}")]
    public async Task<ActionResult<IEnumerable<Notificacao>>> GetNotificationsBySubscriptionPeriodId(Guid subscriptionPeriodId)
    {
        var notificacoes = await _notificacaoService.GetNotificationsBySubscriptionPeriodIdAsync(subscriptionPeriodId);
        return Ok(notificacoes);
    }
    
  
}