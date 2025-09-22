using Domain.Ofertas;
using Domain.Produtos;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BackendApi.Persistence.Configurations;

public class ProdutoOfertaConfig : IEntityTypeConfiguration<ProdutoOferta>
{
    public void Configure(EntityTypeBuilder<ProdutoOferta> builder)
    {
        builder.HasKey(po => new { po.OfertaId, po.ProdutoId, po.DataEntrega });

        builder.HasOne(po => po.Produto)
            .WithMany()
            .HasForeignKey(po => po.ProdutoId);

        builder.Property(po => po.DataEntrega)
            .HasColumnType("date");
        
    }
}
