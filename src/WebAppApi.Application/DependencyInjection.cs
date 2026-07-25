using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using WebAppApi.Application.Abstractions.Services;
using WebAppApi.Application.Services;

namespace WebAppApi.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<IEmployeeService, EmployeeService>();
        services.AddValidatorsFromAssembly(typeof(DependencyInjection).Assembly);

        return services;
    }
}
