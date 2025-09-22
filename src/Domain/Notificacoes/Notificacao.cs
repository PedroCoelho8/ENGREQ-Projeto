using System.Text.Json.Serialization;

namespace Domain.Notificacoes;

    public class Notificacao
    {
        public Guid Id { get; private set; } = Guid.NewGuid();
        public string Title { get; private set; }
        public string Message { get; private set; }
        public DateTime CreatedAt { get; private set; } = DateTime.UtcNow;
        public bool IsRead { get; private set; } = false;

        // Usado para notificações de alteração de oferta (específico para um coprodutor)
        public Guid? UserId { get; private set; }
        
        // Usado para associar a um período de subscrição específico
        public Guid? SubscriptionPeriodId { get; private set; }
        public Guid AmapId { get; set; }
        
        
        
        [JsonConstructor]
        public Notificacao(string title, string message, DateTime createdAt, bool isRead, Guid? userId, Guid? subscriptionPeriodId)
        {
            Title = title;
            Message = message;
            CreatedAt = createdAt;
            IsRead = isRead;
            UserId = userId;
            SubscriptionPeriodId = subscriptionPeriodId;
        }

        // Notificação para o novo período de subscrição
        public static Notificacao CreateForSubscriptionPeriod(string title, string message, Guid subscriptionPeriodId)
        {
                // O construtor agora exige todos os parâmetros, então passamos todos os valores necessários
                return new Notificacao(
                    title, 
                    message, 
                    DateTime.UtcNow,  // A data de criação
                    false,  // Marca como não lido
                    null,   // Sem coprodutor
                    subscriptionPeriodId // ID do período de subscrição
                );
            
        }

        // Notificação de alteração de oferta (Impacta um coprodutor específico)
        public static Notificacao CreateForOfferUpdate(string title, string message, Guid userId)
        {
            // O construtor agora exige todos os parâmetros, então passamos todos os valores necessários
            return new Notificacao(
                title, 
                message, 
                DateTime.UtcNow,  // A data de criação
                false,  // Marca como não lido
                userId,   // Sem Id coprodutor
                null // Sem periodo de subscricao
            );
        }

        // Método para marcar a notificação como lida
        public void MarkAsRead()
        {
            IsRead = true;
        }
    }
