using HU_M6.Application.Interfaces;
using HU_M6.Application.Services;
using Microsoft.Extensions.DependencyInjection;

namespace HU_M6.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<IProductService, ProductService>();
        services.AddScoped<IClientService, ClientService>();
        services.AddScoped<ISaleService, SaleService>();
        services.AddScoped<IAuthService, AuthService>();

        return services;
    }
}
