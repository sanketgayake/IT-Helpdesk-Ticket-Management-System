using Helpdesk.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Helpdesk.Infrastructure.Persistence.Configurations
{
    public class CategoryConfiguration
        : IEntityTypeConfiguration<Category>
    {
        public void Configure(
            EntityTypeBuilder<Category> builder)
        {
            builder.ToTable("Categories");

            builder.HasKey(c => c.Id);

            builder.Property(c => c.CategoryName)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(c => c.Description)
                .HasMaxLength(500)
                .IsRequired(false);

            builder.Property(c => c.IsActive)
                .HasDefaultValue(true);


            builder.HasData(
             new Category
             {
                 Id = 1,
                 CategoryName = "Hardware",
                 Description = "Computer and device issues",
                 IsActive = true
             },
             new Category
             {
                 Id = 2,
                 CategoryName = "Software",
                 Description = "Application and software issues",
                 IsActive = true
             },
             new Category
             {
                 Id = 3,
                 CategoryName = "Network",
                 Description = "Internet and connectivity issues",
                 IsActive = true
             },
             new Category
             {
                 Id = 4,
                 CategoryName = "Access & Permissions",
                 Description = "Account access and permission issues",
                 IsActive = true
             },
             new Category
             {
                 Id = 5,
                 CategoryName = "Email",
                 Description = "Email-related issues",
                 IsActive = true
             },
             new Category
             {
                 Id = 6,
                 CategoryName = "Other",
                 Description = "General IT support issues",
                 IsActive = true
             }

             );
        }
    }
}