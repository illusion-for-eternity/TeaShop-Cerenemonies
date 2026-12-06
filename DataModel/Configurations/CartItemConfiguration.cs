using DataModel.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DataModel.Configurations
{
    public class CartItemConfiguration : IEntityTypeConfiguration<CartItem>
    {
        public void Configure(EntityTypeBuilder<CartItem> builder)
        {
            builder.HasKey(i => i.CartItemId);
            builder.Property(i => i.Quantity).IsRequired();
            builder.HasOne(i => i.Cart).WithMany(c => c.Items).HasForeignKey(i => i.CartId).IsRequired();
            builder.HasOne(i => i.Tea).WithMany().HasForeignKey(i => i.TeaId).IsRequired();
            builder.HasIndex(i => new { i.CartId, i.TeaId }).IsUnique();
        }
    }
}