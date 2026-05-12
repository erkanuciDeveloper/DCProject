using System.Reflection;
using DCService.Application.Common.Behaviors;
using DCService.Application.Features.Users.Commands.CreateUser;
using FluentValidation;
using MediatR;
using Microsoft.Extensions.DependencyInjection;

namespace DCService.Application;

/// <summary>
/// Uygulama katmanı: MediatR, FluentValidation, pipeline davranışları.
/// </summary>
public static class DependencyInjection
{
    private static readonly Assembly ApplicationAssembly = typeof(CreateUserCommand).Assembly;

    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(ApplicationAssembly));

        services.AddValidatorsFromAssembly(ApplicationAssembly);

        services.AddTransient(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));

        return services;
    }
}
