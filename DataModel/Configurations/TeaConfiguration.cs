using DataModel.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DataModel.Configurations
{
    public class TeaConfiguration : IEntityTypeConfiguration<Tea>
    {
        public void Configure(EntityTypeBuilder<Tea> builder)
        {
            builder.HasKey(t => t.TeaId);

            builder.Property(p => p.Name).IsRequired().HasMaxLength(25);
            builder.Property(p => p.Type).IsRequired().HasMaxLength(10);
            builder.Property(p => p.Origin).IsRequired().HasMaxLength(40);
            builder.Property(p => p.SizeInGrams).IsRequired();
            builder.Property(p => p.HealthBenefit).HasMaxLength(30);
            builder.Property(p => p.Ingridients).HasMaxLength(40);
            builder.Property(p => p.Price).IsRequired().HasPrecision(18, 2);

            builder.HasOne(t => t.Brand).WithMany(b => b.Teas).HasForeignKey(t => t.BrandId).IsRequired(true); ;
        }
    }
}


