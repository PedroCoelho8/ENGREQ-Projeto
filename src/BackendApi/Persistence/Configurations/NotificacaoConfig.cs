using Domain.Notificacoes;
using Domain.Subscricoes;
using Domain.Co_produtores;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BackendApi.Persistence.Configurations;

public class NotificacaoConfig : IEntityTypeConfiguration<Notificacao>
{
    public void Configure(EntityTypeBuilder<Notificacao> builder)
    {
        // Chave primária
        builder.HasKey(n => n.Id);

        // Configurações de propriedades
        builder.Property(n => n.Title)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(n => n.Message)
            .IsRequired()
            .HasMaxLength(1000);

        builder.Property(n => n.CreatedAt)
            .IsRequired();

        builder.Property(n => n.IsRead)
            .IsRequired();

        // Relacionamento opcional com SubscriptionPeriod
        builder.HasOne<SubscriptionPeriod>()
            .WithMany()
            .HasForeignKey(n => n.SubscriptionPeriodId)
            .IsRequired(false)
            .OnDelete(DeleteBehavior.Cascade);
        
        builder.Property(n => n.AmapId).IsRequired();
    }
}