using Domain.Ofertas;
using Domain.Produtos;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BackendApi.Persistence.Configurations;

public class CabazOfertaConfig : IEntityTypeConfiguration<CabazOferta>
{
    public void Configure(EntityTypeBuilder<CabazOferta> builder)
    {
        builder.HasKey(co => new { co.OfertaId, co.CabazId, co.DataEntrega });

        builder.HasOne(co => co.Cabaz)
            .WithMany()
            .HasForeignKey(co => co.CabazId);

        builder.Property(co => co.DataEntrega)
            .HasColumnType("date");
    }
}
