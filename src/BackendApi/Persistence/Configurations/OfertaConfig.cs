using Domain.Ofertas;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BackendApi.Persistence.Configurations;

public class OfertaConfig : IEntityTypeConfiguration<Oferta>
{
    public void Configure(EntityTypeBuilder<Oferta> builder)
    {
        builder.HasKey(o => o.Id);
        builder.Property(o => o.Id).ValueGeneratedOnAdd();
        
        builder.HasOne(o => o.Produtor)
            .WithMany()
            .HasForeignKey(o => o.ProdutorId);

        builder.HasMany(o => o.Produtos)
            .WithOne()
            .HasForeignKey(po => po.OfertaId);

        builder.HasMany(o => o.Cabazes)
            .WithOne()
            .HasForeignKey(co => co.OfertaId);
        
        builder.Property(o => o.FormasPagamento)
            .HasConversion(
                v => v.Select(e => (int)e).ToArray(),
                v => v.Select(e => (FormaPagamento)e).ToList()
            )
            .HasColumnType("integer[]")
            .IsRequired()
            .Metadata.SetValueComparer(
                new ValueComparer<List<FormaPagamento>>(
                    (c1, c2) => c1.SequenceEqual(c2),
                    c => c.Aggregate(0, (a, v) => HashCode.Combine(a, v.GetHashCode())),
                    c => c.ToList()
                )
            );

        builder.Property(o => o.FormasFracionamento)
            .HasConversion(
                v => v.Select(e => (int)e).ToArray(),
                v => v.Select(e => (FormaFracionamento)e).ToList()
            )
            .HasColumnType("integer[]") 
            .IsRequired()
            .Metadata.SetValueComparer(
                new ValueComparer<List<FormaFracionamento>>(
                    (c1, c2) => c1.SequenceEqual(c2),
                    c => c.Aggregate(0, (a, v) => HashCode.Combine(a, v.GetHashCode())),
                    c => c.ToList()
                )
            );

        builder.HasOne(o => o.PeriodoSubscricao)
            .WithMany()
            .HasForeignKey(o => o.PeriodoSubscricaoId);
        
        builder.Property(o => o.TipoOferta)
            .IsRequired()
            .HasConversion<int>();
        
        builder.Property(o => o.AmapId).IsRequired();
    }
}
