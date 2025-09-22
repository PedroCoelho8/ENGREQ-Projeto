using Domain.Catalogos;
using Domain.Produtores;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BackendApi.Persistence.Configurations;

public class ProdutorConfiguration : IEntityTypeConfiguration<Produtor>
{
    public void Configure(EntityTypeBuilder<Produtor> builder)
    {
        builder.HasKey(p => p.Id);

        builder.Property(p => p.Id)
            .ValueGeneratedNever();

        builder.Property(p => p.Nome)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(p => p.Email)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(p => p.IBAN)
            .IsRequired()
            .HasMaxLength(34); // Tamanho máximo do IBAN

        builder.Property(p => p.NumeroTelefone)
            .IsRequired()
            .HasMaxLength(15);
        
        builder.HasMany(p => p.Pagamentos)
            .WithOne()
            .HasForeignKey(pg => pg.DestinatarioId);
        
        builder.Property(p => p.AmapId).IsRequired();
    }
}
