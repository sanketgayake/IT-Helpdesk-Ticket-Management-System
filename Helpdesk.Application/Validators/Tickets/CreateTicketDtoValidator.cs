using FluentValidation;
using Helpdesk.Application.DTOs.Tickets;

namespace Helpdesk.Application.Validators.Tickets;

public class CreateTicketDtoValidator
    : AbstractValidator<CreateTicketDto>
{
    public CreateTicketDtoValidator()
    {
        RuleFor(x => x.Title)
            .NotEmpty()
            .WithMessage("Title is required.")
            .MinimumLength(5)
            .WithMessage("Title must contain at least 5 characters.")
            .MaximumLength(200)
            .WithMessage("Title cannot exceed 200 characters.");

        RuleFor(x => x.Description)
            .NotEmpty()
            .WithMessage("Description is required.")
            .MinimumLength(10)
            .WithMessage("Description must contain at least 10 characters.")
            .MaximumLength(2000)
            .WithMessage("Description cannot exceed 2000 characters.");

        RuleFor(x => x.CategoryId)
            .GreaterThan(0)
            .WithMessage("Please select a valid category.");

        RuleFor(x => x.priority)
            .IsInEnum()
            .WithMessage("Invalid ticket priority.");
    }
}