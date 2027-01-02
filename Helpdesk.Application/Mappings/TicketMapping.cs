using Helpdesk.Application.DTOs.Tickets;
using Helpdesk.Domain.Entities;

namespace Helpdesk.Application.Mappings;

public static class TicketMapping
{
    // Create DTO to Entity
    public static Ticket ToEntity(
        this CreateTicketDto dto)
    {
        return new Ticket
        {
            Title = dto.Title,
            Description = dto.Description,
            CategoryId = dto.CategoryId,
            Priority = dto.priority
        };
    }

    // Entity to Response DTO
    public static TicketResponseDto ToResponseDto(
        this Ticket ticket)
    {
        return new TicketResponseDto
        {
            Id = ticket.Id,
            TicketNumber = ticket.TicketNumber,
            Title = ticket.Title,
            Description = ticket.Description,
            CategoryId = ticket.CategoryId,
            CreatedBy = ticket.CreatedBy,
            AssignedTo = ticket.AssignedTo,
            Priority = ticket.Priority,
            Status = ticket.Status,
            Resolution = ticket.Resolution,
            CreatedAt = ticket.CreatedAt,
            UpdatedAt = ticket.UpdatedAt,
            ResolvedAt = ticket.ResolvedAt,
            ClosedAt = ticket.ClosedAt
        };
    }

    // Update DTO to Existing Entity
    public static void UpdateEntity(
        this UpdateTicketDto dto, Ticket ticket)
    {
        ticket.Title = dto.Title;
        ticket.Description = dto.Description;
        ticket.CategoryId = dto.CategoryId;
        ticket.Priority = dto.Priority;
    }
}