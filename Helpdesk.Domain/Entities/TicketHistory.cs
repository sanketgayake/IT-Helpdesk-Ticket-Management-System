namespace Helpdesk.Domain.Entities
{
    public class TicketHistory
    {
        public int Id { get; set; }

        public int TicketId { get; set; }

        public int ChangedBy { get; set; }

        public string FieldName { get; set; }
            = string.Empty;

        public string? OldValue { get; set; }

        public string? NewValue { get; set; }

        public DateTime ChangedAt { get; set; }
            = DateTime.UtcNow;

        // Navigation Properties

        public Ticket Ticket { get; set; }
            = null!;

        public User ChangedByUser { get; set; }
            = null!;
    }
}