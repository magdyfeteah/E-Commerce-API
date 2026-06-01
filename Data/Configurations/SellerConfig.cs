using ECommerce.Models.User;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ECommerce.Data.Configurations
{
    public class SellerConfig : IEntityTypeConfiguration<Seller>
    {
        public void Configure(EntityTypeBuilder<Seller> builder)
        {
            builder.Property(p=>p.StoreName)
            .HasColumnType("varchar")
            .HasMaxLength(100)
            .IsRequired();

            builder.Property(p=>p.StoreDescription)
            .HasColumnType("varchar")
            .HasMaxLength(255)
            .IsRequired();

            builder.Property(p=>p.StoreAddress)
            .HasColumnType("varchar")
            .HasMaxLength(255)
            .IsRequired();

            

        }
    }
}