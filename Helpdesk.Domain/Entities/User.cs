using Helpdesk.Domain.Common;
using Helpdesk.Domain.Enties;
using Helpdesk.Domain.Enums;

namespace Helpdesk.Domain.Entities
{
    public class User : BaseEntity
    {
        public string FullName { get; set; }
            = string.Empty;

        public string Email { get; set; }
            = string.Empty;

        public string PasswordHash { get; set; }
            = string.Empty;

        public UserRole Role { get; set; }
            = UserRole.Employee;

        public int DepartmentId { get; set; }

        public bool IsActive { get; set; } = true;

        // Navigation Properties

        public Department Department { get; set; }
            = null!;

        public ICollection<Ticket> CreatedTickets { get; set; }
            = new List<Ticket>();

        public ICollection<Ticket> AssignedTickets { get; set; }
            = new List<Ticket>();


        public ICollection<TicketCommnet> Ticketcomments { get; set; }
            = new List<TicketCommnet>();

        public ICollection<TicketHistory> TicketHistories { get; set; }
             = new List<TicketHistory>();
    }
}