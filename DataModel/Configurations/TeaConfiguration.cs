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

            builder.Property(t => t.Name).IsRequired().HasMaxLength(100);
            builder.Property(t => t.Type).IsRequired().HasMaxLength(10);
            builder.Property(t => t.Origin).IsRequired().HasMaxLength(100);
            builder.Property(t => t.SizeInGrams).IsRequired();
            builder.Property(t => t.HealthBenefit).HasMaxLength(100);
            builder.Property(t => t.Ingridients).HasMaxLength(100);
            builder.Property(t => t.Price).IsRequired().HasPrecision(18, 2);

            builder.HasOne(t => t.Brand).WithMany(b => b.Teas).HasForeignKey(t => t.BrandId).IsRequired(true); ;
        }
    }
}


