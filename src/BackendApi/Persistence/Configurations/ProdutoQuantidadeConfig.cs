using Domain.Subscricoes;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BackendApi.Persistence.Configurations;

public class ProdutoQuantidadeConfig : IEntityTypeConfiguration<ProdutoQuantidade>
{
    public void Configure(EntityTypeBuilder<ProdutoQuantidade> builder)
    {
        builder.HasKey(pq => new { pq.EntregaId, pq.ProdutoId });

        builder.Property(pq => pq.Quantidade).IsRequired();
        
        builder.HasOne(pq => pq.Produto)
            .WithMany()
            .HasForeignKey(pq => pq.ProdutoId);
        
        builder.ToTable("SubscricaoProdutos");
    }
}