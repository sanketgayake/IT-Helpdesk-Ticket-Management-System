using Helpdesk.Domain.Common;
using Helpdesk.Domain.Enums;


namespace Helpdesk.Domain.Entities
{
    public class Ticket : BaseEntity
    {
        public string TicketNumber { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public int CategoryId { get; set; }
        public int CreatedBy { get; set; }
        public int? AssignedTo { get; set; }

        public TicketPriority Priority { get; set; } = TicketPriority.Medium;

        public TicketStatus Status { get; set; } = TicketStatus.Open;

        public string ? Resolution { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public DateTime? ResolvedAt { get; set; }
        public DateTime? ClosedAt { get; set; }

        public Category Category { get; set; } = null!;

        public User Creator { get; set; } = null!;
        public User ? Assignee { get; set; }


        public ICollection<TicketComment> Comments { get; set; } = new List<TicketComment>();
        public ICollection<TicketHistory> Histories { get; set; } = new List<TicketHistory>();

    }

}