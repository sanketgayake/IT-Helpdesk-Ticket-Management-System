using Helpdesk.Application.Interfaces.Services;
using Helpdesk.Application.DTOs.Tickets;
using Microsoft.AspNetCore.Mvc;
using FluentValidation;

namespace Helpdesk.API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class TicketsController : ControllerBase
{
    private readonly ITicketService _ticketService;
    private readonly IValidator<CreateTicketDto> _createValidator;
    private readonly IValidator<UpdateTicketDto> _updateValidator;

    // Constructor Dependency Injection
    public TicketsController(
        ITicketService ticketService,
        IValidator<CreateTicketDto> createValidator,
        IValidator<UpdateTicketDto> updateValidator)
    {
        _ticketService = ticketService;
        _createValidator = createValidator;
        _updateValidator = updateValidator;
    }

    // GET: api/tickets
    [HttpGet]
    public async Task<IActionResult> GetAllTickets()
    {
        var tickets = await _ticketService.GetAllAsync();

        return Ok(tickets);
    }

    // GET: api/tickets/1
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetTicketById(int id)
    {
        var ticket = await _ticketService.GetByIdAsync(id);

        if (ticket == null)
        {
            return NotFound(new
            {
                Message = $"Ticket with ID {id} not found."
            });
        }

        return Ok(ticket);
    }

    // POST: api/tickets
    [HttpPost]
    public async Task<IActionResult> CreateTicket(
        [FromBody] CreateTicketDto dto)
    {
        var validationResult =
            await _createValidator.ValidateAsync(dto);

        if (!validationResult.IsValid)
        {
            return BadRequest(new
            {
                Message = "Validation failed.",
                Errors = validationResult.Errors.Select(e => new
                {
                    e.PropertyName,
                    e.ErrorMessage
                })
            });
        }

        // Temporary User ID until JWT implementation
        int userId = 1;

        var ticket = await _ticketService.CreateAsync(dto, userId);

        return CreatedAtAction(
            nameof(GetTicketById),
            new { id = ticket.Id },
            ticket);
    }

    // PUT: api/tickets/1
    [HttpPut("{id:int}")]
    public async Task<IActionResult> UpdateTicket(
        int id,
        [FromBody] UpdateTicketDto dto)
    {
        var validationResult =
            await _updateValidator.ValidateAsync(dto);

        if (!validationResult.IsValid)
        {
            return BadRequest(new
            {
                Message = "Validation failed.",
                Errors = validationResult.Errors.Select(e => new
                {
                    e.PropertyName,
                    e.ErrorMessage
                })
            });
        }

        var isUpdated = await _ticketService.UpdateAsync(id, dto);

        if (!isUpdated)
        {
            return NotFound(new
            {
                Message = $"Ticket with ID {id} not found."
            });
        }

        return NoContent();
    }

    // DELETE: api/tickets/4
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteTicket(int id)
    {
        var isDeleted = await _ticketService.DeleteAsync(id);

        if (!isDeleted)
        {
            return NotFound(new
            {
                Message = $"Ticket with ID {id} not found."
            });
        }

        return NoContent();
    }


}