using Helpdesk.Domain.Entities;
using Helpdesk.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Helpdesk.Infrastructure.Persistence.Configurations
{
    public class TicketConfiguration
        : IEntityTypeConfiguration<Ticket>
    {
        public void Configure(
            EntityTypeBuilder<Ticket> builder)
        {
            builder.ToTable("Tickets");

            builder.HasKey(t => t.Id);

            builder.Property(t => t.TicketNumber)
                .IsRequired()
                .HasMaxLength(30);

            builder.HasIndex(t => t.TicketNumber)
                .IsUnique();

            builder.Property(t => t.Title)
                .IsRequired()
                .HasMaxLength(200);

            builder.Property(t => t.Description)
                .IsRequired();

            builder.Property(t => t.Priority)
             .HasConversion<int>()
             .HasDefaultValue(TicketPriority.Medium)
             .HasSentinel((TicketPriority)0);

            builder.Property(t => t.Status)
                .HasConversion<int>()
                .HasDefaultValue(TicketStatus.Open)
                .HasSentinel((TicketStatus)0);

            builder.Property(t => t.Resolution)
                .IsRequired(false);

            builder.Property(t => t.CreatedAt)
                .IsRequired();

            builder.Property(t => t.UpdatedAt)
                .IsRequired(false);

            builder.Property(t => t.ResolvedAt)
                .IsRequired(false);

            builder.Property(t => t.ClosedAt)
                .IsRequired(false);

            // Category Relationship

            builder.HasOne(t => t.Category)
                .WithMany(c => c.Tickets)
                .HasForeignKey(t => t.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);

            // Ticket Creator Relationship

            builder.HasOne(t => t.Creator)
                .WithMany(u => u.CreatedTickets)
                .HasForeignKey(t => t.CreatedBy)
                .OnDelete(DeleteBehavior.Restrict);

            // Ticket Assignee Relationship

            builder.HasOne(t => t.Assignee)
                .WithMany(u => u.AssignedTickets)
                .HasForeignKey(t => t.AssignedTo)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}