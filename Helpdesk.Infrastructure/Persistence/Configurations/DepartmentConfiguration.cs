using Helpdesk.Domain.Enties;
using Helpdesk.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Helpdesk.Infrastructure.Persistence.Configurations
{
    public class DepartmentConfiguration
        : IEntityTypeConfiguration<Department>
    {
        public void Configure(
            EntityTypeBuilder<Department> builder)
        {
            builder.ToTable("Departments");

            builder.HasKey(d => d.Id);

            builder.Property(d => d.DepartmentName)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(d => d.IsActive)
                .HasDefaultValue(true);




            builder.HasData(
                new Department
                {
                    Id = 1,
                    DepartmentName = "Information Technology",
                    IsActive = true
                },
                new Department
                {
                    Id = 2,
                    DepartmentName = "Human Resources",
                    IsActive = true
                },
                new Department
                {
                    Id = 3,
                    DepartmentName = "Finance",
                    IsActive = true
                },
                new Department
                {
                    Id = 4,
                    DepartmentName = "Sales",
                    IsActive = true
                },
                new Department
                {
                    Id = 5,
                    DepartmentName = "Operations",
                    IsActive = true
                }

                );


        }
    }
}