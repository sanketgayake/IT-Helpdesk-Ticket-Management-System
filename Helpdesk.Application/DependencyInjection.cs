using FluentValidation;
using Helpdesk.Application.Interfaces.Services;
using Helpdesk.Application.Services;
using Microsoft.Extensions.DependencyInjection;

namespace Helpdesk.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(
        this IServiceCollection services)
    {
        // Register Application Services
        services.AddScoped<ITicketService, TicketService>();

        // Register FluentValidation Validators
        services.AddValidatorsFromAssembly(
            typeof(DependencyInjection).Assembly);

        return services;
    }
}