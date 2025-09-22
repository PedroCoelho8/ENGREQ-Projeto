using Domain.Produtos;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BackendApi.Persistence.Configurations;

public class CabazConfiguration : IEntityTypeConfiguration<Cabaz>
{
    public void Configure(EntityTypeBuilder<Cabaz> builder)
    {
        builder.HasKey(cb => cb.Id);

        builder.Property(cb => cb.Id)
            .ValueGeneratedNever();

        builder.Property(cb => cb.Nome)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(cb => cb.Descricao)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(cb => cb.Preco)
            .IsRequired();

        builder.Property(cb => cb.UnidadeMedida)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(cb => cb.Fotografia);

        builder.HasMany(cb => cb.Produtos)
            .WithMany();

        builder.Property(cb => cb.AmapId).IsRequired();
    }
}
