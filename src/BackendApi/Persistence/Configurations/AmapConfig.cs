using Domain.Amaps;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BackendApi.Persistence.Configurations;

public class AmapConfig : IEntityTypeConfiguration<Amap>
{
    public void Configure(EntityTypeBuilder<Amap> builder)
    {
        builder.HasKey(p => p.Id);

        builder.Property(p => p.Id).ValueGeneratedOnAdd();
        builder.Property(p => p.Nome).IsRequired();
    }
}