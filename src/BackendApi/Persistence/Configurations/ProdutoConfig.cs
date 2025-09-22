using Domain.Produtos;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BackendApi.Persistence.Configurations;

public class ProdutoConfiguration : IEntityTypeConfiguration<Produto>
{
    public void Configure(EntityTypeBuilder<Produto> builder)
    {
        builder.HasKey(p => p.Id);

        builder.Property(p => p.Id)
            .ValueGeneratedNever();

        builder.Property(p => p.Nome)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(p => p.Descricao)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(p => p.Preco)
            .IsRequired();

        builder.Property(p => p.UnidadeMedida)
            .IsRequired()
            .HasMaxLength(50);
        
          builder.Property(p => p.Fotografia)
            .HasColumnType("bytea");
          
          builder.Property(p => p.AmapId).IsRequired();
    }
}
