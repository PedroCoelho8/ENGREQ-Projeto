using BackendApi.Persistence;
using Domain.Notificacoes;
using Microsoft.EntityFrameworkCore;
using BackendApi.Persistence.Dao.Interfaces;

namespace BackendApi.Persistence.Dao;


    public class NotificacaoDao : INotificacaoDao
    {
        private readonly BackendContext _context;

        public NotificacaoDao(BackendContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }
        
        //Metodo para buscar todas as notificacoes
        public async Task<IEnumerable<Notificacao>> GetAllAsync()
        {
            return await _context.Notificacoes.ToListAsync();
        }


        // Método para adicionar uma nova notificação
        public async Task AddNotificationAsync(Notificacao notificacao)
        {
            _context.Notificacoes.Add(notificacao);
            await _context.SaveChangesAsync();
        }

        // Método para buscar notificações por CoprodutorId
        public async Task<IEnumerable<Notificacao>> GetNotificationsByCoprodutorIdAsync(Guid coprodutorId)
        {
            return await _context.Notificacoes
                .Where(n => n.UserId == coprodutorId)
                .ToListAsync();
        }

        // Método para buscar notificações por SubscriptionPeriodId
        public async Task<IEnumerable<Notificacao>> GetNotificationsBySubscriptionPeriodIdAsync(Guid subscriptionPeriodId)
        {
            return await _context.Notificacoes
                .Where(n => n.SubscriptionPeriodId == subscriptionPeriodId)
                .ToListAsync();
        }
        
        
    }
