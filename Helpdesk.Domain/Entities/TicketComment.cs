using Helpdesk.Domain.Common;
namespace Helpdesk.Domain.Entities
{ 
   public class TicketCommnet : BaseEntity
{
    public int TicketId { get; set; }
    public int UserId { get; set; }

    public string Comment { get; set; } = string.Empty;

    public Ticket Ticket { get; set; } = null!;

    public User User { get; set; } = null!;

}
}