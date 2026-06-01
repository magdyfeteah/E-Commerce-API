using ECommerce.Models.Orders;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ECommerce.Data.Configurations
{
    public class OrderItemConfig : IEntityTypeConfiguration<OrderItem>
    {
        public void Configure(EntityTypeBuilder<OrderItem> builder)
        {
            builder.HasKey(k=>k.Id);

            builder.Property(p=>p.Id)
            .ValueGeneratedOnAdd();

           

            builder.Property(p=>p.Quantity)
            .HasColumnType("int")
            .IsRequired();

            builder.Property(p=>p.UnitPrice)
            .HasColumnType("Decimal(18,2)")
            .IsRequired();

            builder.Property(p=>p.DiscountPercentage)
            .HasColumnType("Decimal(18,2)")
            .IsRequired();

            builder.Property(p=>p.FinalPrice)
            .HasColumnType("Decimal(18,2)")
            .IsRequired();

            builder.HasOne(oi=>oi.Order)
            .WithMany(o=>o.OrderItems)
            .HasForeignKey(oi=>oi.OrderId)
            .IsRequired()
            .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(oi=>oi.Product)
            .WithMany(p=>p.OrderItems)
            .HasForeignKey(oi=>oi.ProductId)
            .IsRequired();

            builder.ToTable("OrderItems");
            
        }
    }
}