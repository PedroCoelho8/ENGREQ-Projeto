using Domain.Pagamentos;
using Domain.Subscricoes;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BackendApi.Persistence.Configurations;

public class PagamentoConfig : IEntityTypeConfiguration<Pagamento>
{
    public void Configure(EntityTypeBuilder<Pagamento> builder)
    {
        builder.HasKey(p => p.Id);

        builder.Property(p => p.Id).IsRequired();
        builder.Property(p => p.DataPagamento).IsRequired();
        builder.Property(p => p.RemetenteId).IsRequired();
        builder.Property(p => p.RemetenteIban).IsRequired();
        builder.Property(p => p.DestinatarioId).IsRequired();
        builder.Property(p => p.DestinatarioIban).IsRequired();
        builder.Property(p => p.EstadoPagamento).HasConversion<int>().IsRequired();
        builder.Property(p => p.Quantia).IsRequired();


        builder.HasOne<Subscricao>()
            .WithMany(s => s.Pagamentos)
            .HasForeignKey(p => p.SubscricaoId);
        
        builder.ToTable("Pagamentos");
    }
}