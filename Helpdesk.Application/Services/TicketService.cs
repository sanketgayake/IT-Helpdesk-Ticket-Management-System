using Helpdesk.Application.DTOs.Tickets;
using Helpdesk.Application.Interfaces.Repositories;
using Helpdesk.Application.Interfaces.Services;
using Helpdesk.Application.Mappings;
using Helpdesk.Domain.Enums;

namespace Helpdesk.Application.Services;

public class TicketService : ITicketService
{
    private readonly ITicketRepository _ticketRepository;

    public TicketService(ITicketRepository ticketRepository)
    {
        _ticketRepository = ticketRepository;
    }

    // Get All Tickets
    public async Task<IEnumerable<TicketResponseDto>> GetAllAsync()
    {
        var tickets = await _ticketRepository.GetAllAsync();

        return tickets.Select(t => t.ToResponseDto()).ToList();
    }

    // Get Ticket By Id
    public async Task<TicketResponseDto?> GetByIdAsync(int id)
    {
        var ticket = await _ticketRepository.GetByIdAsync(id);

        return ticket?.ToResponseDto();
    }

    // Create Ticket
    public async Task<TicketResponseDto> CreateAsync(
        CreateTicketDto dto, int userId)
    {
        var ticket = dto.ToEntity();

        ticket.TicketNumber = $"TKT-{Guid.NewGuid():N}"[..30];
        ticket.CreatedBy = userId;
        ticket.Status = TicketStatus.Open;
        ticket.CreatedAt = DateTime.UtcNow;

        await _ticketRepository.AddAsync(ticket);

        return ticket.ToResponseDto();
    }

    // Update Ticket
    public async Task<bool> UpdateAsync(
        int id, UpdateTicketDto dto)
    {
        var ticket = await _ticketRepository.GetByIdAsync(id);

        if (ticket == null)
            return false;

        dto.UpdateEntity(ticket);

        ticket.UpdatedAt = DateTime.UtcNow;

        await _ticketRepository.UpdateAsync(ticket);

        return true;
    }

    // Delete Ticket
    public async Task<bool> DeleteAsync(int id)
    {
        var ticket = await _ticketRepository.GetByIdAsync(id);

        if (ticket == null)
            return false;

        await _ticketRepository.DeleteAsync(ticket);

        return true;
    }
}