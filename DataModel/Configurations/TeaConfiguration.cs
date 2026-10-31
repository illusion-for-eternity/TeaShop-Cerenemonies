using DataModel.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DataModel.Configurations
{
    public class TeaConfiguration : IEntityTypeConfiguration<Tea>
    {
        public void Configure(EntityTypeBuilder<Tea> builder)
        {
            builder.Property(p => p.Name).IsRequired().HasMaxLength(25);
            builder.Property(p => p.Type).IsRequired().HasMaxLength(10);
            builder.Property(p => p.Origin).IsRequired().HasMaxLength(40);
            builder.Property(p => p.SizeInGrams).IsRequired();
            builder.Property(p => p.HealthBenefit).HasMaxLength(30);
            builder.Property(p => p.Ingridients).IsRequired().HasMaxLength(40);
            builder.Property(p => p.Price).IsRequired();
            builder.Property(p => p.Brand).IsRequired();
        }
    }
}