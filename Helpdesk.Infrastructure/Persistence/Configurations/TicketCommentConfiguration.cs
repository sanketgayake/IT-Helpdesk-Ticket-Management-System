using Helpdesk.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Helpdesk.Infrastructure.Persistence.Configurations
{
    public class TicketCommentConfiguration
        : IEntityTypeConfiguration<TicketCommnet>
    {
        public void Configure(
            EntityTypeBuilder<TicketCommnet> builder)
        {
            builder.ToTable("TicketComments");

            builder.HasKey(tc => tc.Id);

            builder.Property(tc => tc.Comment)
                .IsRequired()
                .HasMaxLength(2000);

            builder.Property(tc => tc.CreatedAt)
                .IsRequired();

            // Ticket Relationship

            builder.HasOne(tc => tc.Ticket)
                .WithMany(t => t.Comments)
                .HasForeignKey(tc => tc.TicketId)
                .OnDelete(DeleteBehavior.Restrict);

            // User Relationship

            builder.HasOne(tc => tc.User)
                .WithMany(u => u.Ticketcomments)
                .HasForeignKey(tc => tc.UserId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}