using ECommerce.Models.User;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ECommerce.Data.Configurations
{
    public class UserConfig : IEntityTypeConfiguration<User>
    {
        public void Configure(EntityTypeBuilder<User> builder)
        {
            builder.HasKey(k=>k.Id);

            builder.Property(p=>p.Id)
            .IsRequired()
            .ValueGeneratedOnAdd();
            

            builder.Property(p=>p.FullName)
            .HasColumnType("Varchar")
            .HasMaxLength(255)
            .IsRequired();
            
            builder.Property(p=>p.Email)
            .HasColumnType("Varchar")
            .HasMaxLength(255)
            .IsRequired();

            builder.Property(p=>p.Password)
            .HasColumnType("Varchar")
            .HasMaxLength(255)
            .IsRequired();

            builder.HasDiscriminator(p=>p.Role)
            .HasValue<Customer>("Customer")
            .HasValue<Admin>("Admin")
            .HasValue<Seller>("Seller");

            builder.ToTable("Users");

        }
    }
}