using Helpdesk.Application.DTOs.Tickets;

namespace Helpdesk.Application.Interfaces.Services;

public interface ITicketService
{
    Task<IEnumerable<TicketResponseDto>> GetAllAsync();

    Task<TicketResponseDto?> GetByIdAsync(int id);

    Task<TicketResponseDto> CreateAsync(
        CreateTicketDto dto, int userId);

    Task<bool> UpdateAsync(
        int id, UpdateTicketDto dto);

    Task<bool> DeleteAsync(int id);
}