using ECommerce.Models.Catalog;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ECommerce.Data.Configurations
{
    public class ProductsConfig : IEntityTypeConfiguration<Product>
    {
        public void Configure(EntityTypeBuilder<Product> builder)
        {
            builder.HasKey(k=>k.Id);
            builder.Property(p=>p.Id)
            .ValueGeneratedOnAdd();

            builder.Property(p=>p.Name)
            .HasColumnType("Varchar")
            .HasMaxLength(100)
            .IsRequired();

            builder.Property(p=>p.Description)
            .HasColumnType("Varchar")
            .HasMaxLength(255)
            .IsRequired();

            builder.Property(p=>p.UnitPrice)
            .HasColumnType("decimal(18,2)")
            .IsRequired();
            
            builder.Property(p=>p.DiscountPercentage)
            .HasColumnType("decimal(18,2)")
            .IsRequired();

            builder.Property(p=>p.Stock)
            .HasColumnType("int")
            .IsRequired();

            builder.Property(p=>p.Status)
            .HasConversion<string>()
            .IsRequired();

            builder.HasOne(p=>p.Category)
            .WithMany(c=>c.Products)
            .HasForeignKey(p=>p.CategoryId)
            .IsRequired()
            .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(p=>p.Seller)
            .WithMany(s=>s.Products)
            .HasForeignKey(p=>p.SellerId)
            .IsRequired()
            .OnDelete(DeleteBehavior.Cascade);

            builder.ToTable("Products");

        
        }
    }
}