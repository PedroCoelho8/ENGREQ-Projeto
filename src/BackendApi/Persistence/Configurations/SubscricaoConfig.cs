using Domain.Subscricoes;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BackendApi.Persistence.Configurations;

public class SubscricaoConfig : IEntityTypeConfiguration<Subscricao>
{
	public void Configure(EntityTypeBuilder<Subscricao> builder)
	{
		builder.HasKey(s => s.Id);

		builder.Property(s => s.Id).ValueGeneratedOnAdd();
		builder.Property(s => s.IdCoprodutor).IsRequired();
		builder.Property(s => s.IdOferta).IsRequired();
		builder.Property(s => s.SubscriptionPeriodId).IsRequired();

		builder.Property(s => s.EstadoSubscricao)
			.IsRequired()
			.HasConversion<int>();

		builder.Property(s => s.FormaPagamento)
			.IsRequired()
			.HasConversion<int>();

		builder.Property(s => s.FormaFracionamento)
			.IsRequired()
			.HasConversion<int>();

		builder.HasMany(s => s.Pagamentos)
			.WithOne()
			.HasForeignKey(p => p.SubscricaoId);

		builder.HasMany(s => s.Entregas)
			.WithOne()
			.HasForeignKey(e => e.SubscricaoId);
		
		builder.HasOne(s => s.Coprodutor)
			.WithMany()
			.HasForeignKey(s => s.IdCoprodutor);
		
		builder.Property(s => s.AmapId).IsRequired();
		
		builder.ToTable("Subscricoes");
	}
}
