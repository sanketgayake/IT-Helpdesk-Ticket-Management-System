using Helpdesk.Domain.Enums;

namespace Helpdesk.Application.DTOs.Tickets;

public class UpdateTicketDto
{
    public string Title { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public int CategoryId { get; set; }

    public TicketPriority Priority { get; set; }
}