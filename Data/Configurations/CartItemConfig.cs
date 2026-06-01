using ECommerce.Models.Carts;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ECommerce.Data.Configurations
{
    public class CartItemConfig : IEntityTypeConfiguration<CartItem>
    {
        public void Configure(EntityTypeBuilder<CartItem> builder)
        {
            builder.HasKey(k=>k.Id);

            builder.Property(p=>p.Id)
            .ValueGeneratedNever();

            builder.Property(p=>p.Quantity)
            .HasColumnType("int")
            .IsRequired();

            builder.HasOne(c=>c.Cart)
            .WithMany(c=>c.CartItems)
            .HasForeignKey(c=>c.CartId)
            .IsRequired();

            builder.HasOne(c=>c.Product)
            .WithMany(p=>p.CartItems)
            .HasForeignKey(c=>c.ProductId)
            .IsRequired()
            .OnDelete(DeleteBehavior.Restrict);

            builder.ToTable("CartItems");
            
        }
    }
}