// src/Challenge.Application/DependencyInjection.cs
using Microsoft.Extensions.DependencyInjection;

namespace Challenge.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        // Aquí se registrarán los casos de uso y las estrategias
        return services;
    }
}