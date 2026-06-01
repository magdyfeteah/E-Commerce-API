using ECommerce.Models.Carts;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ECommerce.Data.Configurations
{
    public class CartConfig : IEntityTypeConfiguration<Cart>
    {
        public void Configure(EntityTypeBuilder<Cart> builder)
        {
            builder.HasKey(k=>k.Id);
            builder.Property(p=>p.Id)
            .ValueGeneratedOnAdd();

            builder.HasOne(p=>p.Customer)
            .WithOne(c=>c.Cart)
            .HasForeignKey<Cart>(p=>p.CustomerId)
            .IsRequired()
            .OnDelete(DeleteBehavior.Cascade);

            
            builder.ToTable("Carts");
        }
    }
}