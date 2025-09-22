using Domain.Co_produtores;
using Domain.ContaCorrentes;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BackendApi.Persistence.Configurations;

public class CoProdutorConfig : IEntityTypeConfiguration<Coprodutor>
{
    public void Configure(EntityTypeBuilder<Coprodutor> builder)
    {
        builder.HasKey(cp => cp.Id);

        builder.Property(cp => cp.Nome).IsRequired().HasMaxLength(200);
        builder.Property(cp => cp.Email).IsRequired().HasMaxLength(200);
        builder.Property(cp => cp.IBAN).IsRequired().HasMaxLength(34);
        builder.Property(cp => cp.NumeroTelefone).IsRequired().HasMaxLength(15);

        builder.HasOne(cp => cp.ContaCorrente)
            .WithOne()
            .HasForeignKey<ContaCorrente>(cc => cc.CoprodutorId);

        builder.HasMany(cp => cp.Pagamentos)
            .WithOne()
            .HasForeignKey(p => p.RemetenteId);
        
        builder.Property(cp => cp.AmapId).IsRequired();
    }
}