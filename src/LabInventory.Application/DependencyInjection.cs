using LabInventory.Application.Interfaces.Services;
using LabInventory.Application.Services;
using Microsoft.Extensions.DependencyInjection;

namespace LabInventory.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<IChemicalService, ChemicalService>();
        return services;
    }
}
