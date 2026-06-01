using ECommerce.Models.Catalog;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ECommerce.Data.Configurations
{
    public class CategoryConfig : IEntityTypeConfiguration<Category>
    {
        public void Configure(EntityTypeBuilder<Category> builder)
        {
            builder.HasKey(k=>k.Id);
            builder.Property(p=>p.Id)
            .ValueGeneratedOnAdd();

            builder.Property(p=>p.Name)
            .HasColumnType("varchar")
            .HasMaxLength(100)
            .IsRequired();
            
                builder.HasData(
                new Category
                {
                    Id = Guid.Parse("11111111-1111-1111-1111-111111111111"),
                    Name = "Electronics"
                },

                new Category
                {
                    Id = Guid.Parse("22222222-2222-2222-2222-222222222222"),
                    Name = "Fashion"
                },

                new Category
                {
                    Id = Guid.Parse("33333333-3333-3333-3333-333333333333"),
                    Name = "Home"
                },

                new Category
                {
                    Id = Guid.Parse("44444444-4444-4444-4444-444444444444"),
                    Name = "Sports"
                },

                new Category
                {
                    Id = Guid.Parse("55555555-5555-5555-5555-555555555555"),
                    Name = "Books"
                },

                new Category
                {
                    Id = Guid.Parse("66666666-6666-6666-6666-666666666666"),
                    Name = "Beauty"
                },

                new Category
                {
                    Id = Guid.Parse("77777777-7777-7777-7777-777777777777"),
                    Name = "Grocery"
                }
            );

            builder.ToTable("Categories");
        }
    }
}