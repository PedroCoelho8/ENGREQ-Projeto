using Domain.Catalogos;
using Domain.Produtos;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BackendApi.Persistence.Configurations;

public class CatalogoConfiguration : IEntityTypeConfiguration<Catalogo>
{
	public void Configure(EntityTypeBuilder<Catalogo> builder)
	{
		builder.HasKey(c => c.Id);

		builder.Property(c => c.Id)
			.ValueGeneratedNever();

		// builder.HasOne(c => c.Produtor)
		//    .WithOne(p => p.Catalogo)
		//    .HasForeignKey<Catalogo>(c => c.Id)
		//    .IsRequired()
		//    .OnDelete(DeleteBehavior.Restrict);

		builder.HasMany(c => c.Produtos)
			.WithOne()
			.IsRequired()
		    .OnDelete(DeleteBehavior.Cascade);

		builder.HasMany(c => c.Cabazes)
			.WithOne()
			.IsRequired();
	}
}
