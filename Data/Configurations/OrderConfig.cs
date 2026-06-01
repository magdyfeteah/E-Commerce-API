using ECommerce.Models.Orders;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ECommerce.Data.Configurations
{
    public class OrderConfig : IEntityTypeConfiguration<Order>
    {
        public void Configure(EntityTypeBuilder<Order> builder)
        {
            builder.HasKey(k=>k.Id);

            builder.Property(p=>p.Id)
            .ValueGeneratedOnAdd();

            builder.Property(p => p.TransactionId)
            .IsRequired(false); 

            builder.Property(p=>p.TotalAmount)
            .HasColumnType("Decimal(18,2)")
            .IsRequired();

            builder.Property(p=>p.CreatedAt)
            .HasColumnType("Date")
            .IsRequired();

            builder.Property(p=>p.Status)
            .HasConversion<string>()
            .IsRequired();

            builder.HasOne(o=>o.Customer)
            .WithMany(c=>c.Orders)
            .HasForeignKey(o=>o.CustomerId)
            .IsRequired()
            .OnDelete(DeleteBehavior.Restrict);

            builder.ToTable("Orders");
        }
    }
}