using Domain.Entregas;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BackendApi.Persistence.Configurations;

public class EntregaConfig : IEntityTypeConfiguration<Entrega>
{
    public void Configure(EntityTypeBuilder<Entrega> builder)
    {
        builder.HasKey(e => e.Id);
        builder.Property(s => s.Id).ValueGeneratedOnAdd();
        
        builder.Property(e => e.DataEntrega).IsRequired();
        
        builder.Property(e => e.EstadoEntrega)
            .IsRequired()
            .HasConversion<int>();
        
        builder.HasMany(e => e.ProdutosQuantidades)
            .WithOne()
            .HasForeignKey(pq => pq.EntregaId);
        
        builder.Property(pq => pq.AmapId).IsRequired();

        builder.ToTable("Entregas");
    }
}