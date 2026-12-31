using Helpdesk.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Helpdesk.Infrastructure.Persistence.Configurations
{
    public class TicketHistoryConfiguration
        : IEntityTypeConfiguration<TicketHistory>
    {
        public void Configure(
            EntityTypeBuilder<TicketHistory> builder)
        {
            builder.ToTable("TicketHistories");

            builder.HasKey(th => th.Id);

            builder.Property(th => th.FieldName)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(th => th.OldValue)
                .HasMaxLength(500)
                .IsRequired(false);

            builder.Property(th => th.NewValue)
                .HasMaxLength(500)
                .IsRequired(false);

            builder.Property(th => th.ChangedAt)
                .IsRequired();

            // Composite Index

            builder.HasIndex(th => new
            {
                th.TicketId,
                th.ChangedAt
            });

            // Ticket Relationship

            builder.HasOne(th => th.Ticket)
                .WithMany(t => t.Histories)
                .HasForeignKey(th => th.TicketId)
                .OnDelete(DeleteBehavior.Restrict);

            // User Relationship

            builder.HasOne(th => th.ChangedByUser)
                .WithMany(u => u.TicketHistories)
                .HasForeignKey(th => th.ChangedBy)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}