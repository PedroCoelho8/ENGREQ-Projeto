using System.Text;
using BackendApi.Services.Interfaces;
using Domain.Subscricoes;
using Domain.Produtos;
using Domain.Entregas;
using Domain.Co_produtores;
namespace BackendApi.Services;

public class NotificationService(ProdutorService produtorService, IEmailService emailService) : INotificationService
{
    private readonly ProdutorService _produtorService = produtorService ?? throw new ArgumentNullException(nameof(produtorService));
    private readonly IEmailService _emailService = emailService ?? throw new ArgumentNullException(nameof(emailService)); 
    
    public async Task SendNewSubscriptionPeriodNotificationAsync(SubscriptionPeriod subscriptionPeriod)
    {
        var produtores = await _produtorService.GetAllAsync();

        foreach (var produtor in produtores)
        {

            var body = BuildNewEventEmailBody(subscriptionPeriod);

            await _emailService
                .SendWithHtmlBodyAsync(produtor.Email, "Novo periodo de subscrição criado!", body);
        }
    }

    private static string BuildNewEventEmailBody(SubscriptionPeriod subscriptionPeriod)
    {
        var deliveryDatesString = string.Join(", ", subscriptionPeriod.DeliveryDates
            .ConvertAll(date => date.ToString("yyyy-MM-dd")));
        
        StringBuilder body = new StringBuilder();
        body.Append("<html>");
        body.Append("<body>");
        body.Append("<p>Olá!</p>");
        body.Append("<p>Um periodo de subscrição foi criado.</p>");
        body.Append("<p><strong>Data de inicio:</strong> " + subscriptionPeriod.StartDate + "</p>");
        body.Append("<p><strong>Data de fim:</strong> " + subscriptionPeriod.EndDate + "</p>");
        body.Append("<p><strong>Datas de entrega:</strong> " + deliveryDatesString + "</p>");
        body.Append("<p>Cumprimentos,<br>AMAP</p>");
        body.Append("</body>");
        body.Append("</html>");

        return body.ToString();
    }

    public async Task SendEntregaUpdatedNotificationAsync(
        Entrega entrega,
        IDictionary<Guid, int> produtosQuantidadesAntigas,  // Alterado para IDictionary<Guid, int>
        IEnumerable<Produto> produtosAlterados,
        IEnumerable<Coprodutor> coProdutores)
    {
        foreach (var coProdutor in coProdutores)
        {
            var body = BuildEntregaUpdatedEmailBody(entrega, produtosQuantidadesAntigas, produtosAlterados);

            await _emailService
                .SendWithHtmlBodyAsync(coProdutor.Email, "Atualização na entrega de produtos", body);
        }
    }


    private static string BuildEntregaUpdatedEmailBody(
        Entrega entrega,
        IDictionary<Guid, int> produtosQuantidadesAntigas,  // Alterado para IDictionary<Guid, int>
        IEnumerable<Produto> produtosAlterados)
    {
        StringBuilder body = new StringBuilder();
        body.Append("<html>");
        body.Append("<body>");
        body.Append("<p>Olá!</p>");
        body.Append("<p>Uma entrega foi atualizada.</p>");
        body.Append("<p><strong>ID da entrega:</strong> " + entrega.Id + "</p>");
        body.Append("<p><strong>Data da entrega:</strong> " + entrega.DataEntrega + "</p>");
        body.Append("<ul>");

        foreach (var produto in produtosAlterados)
        {
            var quantidadeAntiga = produtosQuantidadesAntigas.TryGetValue(produto.Id, out var antiga)
                ? antiga
                : 0;

            var quantidadeNova = entrega.ProdutosQuantidades
                .FirstOrDefault(pq => pq.ProdutoId.Equals(produto.Id))?.Quantidade ?? 0;

            if (quantidadeAntiga == 0 && quantidadeNova == 0)
            {
            }
            else
            {
                body.Append("<li>");
                body.Append($"<strong>Produto:</strong> {produto.Nome}, ");
                body.Append($"<strong>Quantidade antiga:</strong> {quantidadeAntiga}, ");
                body.Append($"<strong>Nova quantidade:</strong> {quantidadeNova}");
                body.Append("</li>");
            }
            
        }

        body.Append("</ul>");
        body.Append("<p>Cumprimentos,<br>AMAP</p>");
        body.Append("</body>");
        body.Append("</html>");

        return body.ToString();
    }



}