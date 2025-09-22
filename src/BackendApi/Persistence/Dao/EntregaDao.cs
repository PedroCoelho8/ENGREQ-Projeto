using BackendApi.Persistence.Dao.Interfaces;
using Domain.Entregas;
using Domain.Subscricoes;
using Domain.Notificacoes;
using Microsoft.EntityFrameworkCore;
using BackendApi.Services.Interfaces;


namespace BackendApi.Persistence.Dao;

public class EntregaDao : IEntregaDao
{
    private readonly BackendContext _context;
    private readonly IProdutoService _produtoService;
    private readonly ICoprodutorService _coprodutorService;
    private readonly INotificationService _notificationService;
    
    private readonly INotificacaoDao _notificacaoDao;



    public EntregaDao(
        IProdutoService produtoService,
        ICoprodutorService coprodutorService,
        INotificationService notificationService,
        INotificacaoDao notificacaoDao,
        BackendContext context)
    {
        _produtoService = produtoService ?? throw new ArgumentNullException(nameof(produtoService));
        _coprodutorService = coprodutorService ?? throw new ArgumentNullException(nameof(coprodutorService));
        _notificationService = notificationService ?? throw new ArgumentNullException(nameof(notificationService));
        _notificacaoDao = notificacaoDao ?? throw new ArgumentNullException(nameof(notificacaoDao));
        _context = context ?? throw new ArgumentNullException(nameof(context));
    }



    public async Task<Entrega?> UpdateProdutosQuantidadesEntrega(Entrega entrega)
       {
           var existingEntrega = await _context.Entregas
               .Include(e => e.ProdutosQuantidades)
               .FirstOrDefaultAsync(e => e.Id == entrega.Id);

           if (existingEntrega == null)
           {
               return null;
           }

           var produtosQuantidadesAntigas = existingEntrega.ProdutosQuantidades
               .ToDictionary(pq => pq.ProdutoId, pq => pq.Quantidade);

           existingEntrega.ProdutosQuantidades.Clear();

           foreach (var produtoQuantidade in entrega.ProdutosQuantidades)
           {
               existingEntrega.ProdutosQuantidades.Add(new ProdutoQuantidade
               {
                   ProdutoId = produtoQuantidade.ProdutoId,
                   Quantidade = produtoQuantidade.Quantidade
               });
           }

           await _context.SaveChangesAsync();

           // Busca informações detalhadas para notificação
           var produtosAlterados = await _produtoService.GetProdutosByIdAsync(entrega.ProdutosQuantidades.Select(pq => pq.ProdutoId));
           var coProdutores = await _coprodutorService.GetCoprodutoresAsync();

           //Envia notificação por email
           await _notificationService.SendEntregaUpdatedNotificationAsync(entrega, produtosQuantidadesAntigas, produtosAlterados, coProdutores);
           
           // Cria a string com as alterações nos produtos e suas quantidades
           var produtoAlteradoMensagem = string.Join(", ", produtosAlterados.Select(produto =>
           {
               var quantidadeAntiga = produtosQuantidadesAntigas.TryGetValue(produto.Id, out var antiga) ? antiga : 0;
               var quantidadeNova = entrega.ProdutosQuantidades.FirstOrDefault(pq => pq.ProdutoId.Equals(produto.Id))?.Quantidade ?? 0;

               if (quantidadeAntiga == 0 && quantidadeNova == 0)
               {
                   return "";
               }
               else
               {
                   return $"{produto.Nome}: {quantidadeAntiga} -> {quantidadeNova}";  
               }
           }));
           
           var coprodutorId = new Guid("3f8c3e92-9af6-4b4a-b9f8-47c9b91e6b59"); //por enquanto fixo

           // Cria a notificação associada à alteração de entrega
           var notificacao = Notificacao.CreateForOfferUpdate(
               "Alteração de Entrega",
               $"A entrega com ID {entrega.Id} foi atualizada. Alterações nos produtos: {produtoAlteradoMensagem}.",
               coprodutorId
           );

            // Salvar a notificação no banco de dados
           await _notificacaoDao.AddNotificationAsync(notificacao);
           
           return existingEntrega;
       }

    public async Task<IEnumerable<Entrega>> GetEntregasAsync()
    {
        return await _context.Entregas
            .Include(e => e.ProdutosQuantidades)
            .ThenInclude(pq => pq.Produto)
            .ToListAsync();
    }
    
    public async Task<IEnumerable<Entrega>> GetEntregasByDataAsync(DateOnly data)
    {
        return await _context.Entregas
            .Where(e => e.DataEntrega == data)
            .Include(e => e.ProdutosQuantidades)
            .ThenInclude(pq => pq.Produto)
            .ToListAsync();
    }
}