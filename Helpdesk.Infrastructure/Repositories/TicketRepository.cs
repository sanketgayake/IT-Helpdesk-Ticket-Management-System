using Helpdesk.Application.Interfaces.Repositories;
using Helpdesk.Domain.Entities;
using Helpdesk.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Helpdesk.Infrastructure.Repositories;

public class TicketRepository : ITicketRepository
{
    private readonly AppDbContext _context;

    public TicketRepository(AppDbContext context)
    {
        _context = context;
    }

    // Get All Tickets
    public async Task<IEnumerable<Ticket>> GetAllAsync()
    {
        return await _context.Tickets
            .AsNoTracking()
            .OrderByDescending(t => t.CreatedAt)
            .ToListAsync();
    }

    // Get Ticket By Id
    public async Task<Ticket?> GetByIdAsync(int id)
    {
        return await _context.Tickets
            .FindAsync(id);
    }

    // Create Ticket
    public async Task AddAsync(Ticket ticket)
    {
        await _context.Tickets.AddAsync(ticket);

        await _context.SaveChangesAsync();
    }

    // Update Ticket
    public async Task UpdateAsync(Ticket ticket)
    {
        _context.Tickets.Update(ticket);

        await _context.SaveChangesAsync();
    }

    // Delete Ticket
    public async Task DeleteAsync(Ticket ticket)
    {
        _context.Tickets.Remove(ticket);

        await _context.SaveChangesAsync();
    }
}