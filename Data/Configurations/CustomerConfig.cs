using ECommerce.Models.User;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ECommerce.Data.Configurations
{
    public class CustomerConfig : IEntityTypeConfiguration<Customer>
    {
        public void Configure(EntityTypeBuilder<Customer> builder)
        {
            builder.Property(p=>p.Address)
            .HasColumnType("Varchar")
            .HasMaxLength(255)
            .IsRequired();

            builder.Property(p=>p.City)
            .HasColumnType("Varchar")
            .HasMaxLength(50)
            .IsRequired();

            builder.Property(p=>p.Phone)
            .HasColumnType("Varchar")
            .HasMaxLength(50)
            .IsRequired();
            
        
        }
    }
}