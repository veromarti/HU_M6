using HU_M6.Application.Interfaces;
using HU_M6.Domain.Entities;
using HU_M6.Infrastructure.Persistence;
using HU_M6.Infrastructure.Security;
using HU_M6.Infrastructure.Seeding;
using HU_M6.Infrastructure.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace HU_M6.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddSingleton(new JwtOptions
        {
            Issuer = configuration["Jwt:Issuer"] ?? "HU_M6",
            Audience = configuration["Jwt:Audience"] ?? "HU_M6",
            Key = configuration["Jwt:Key"] ?? "change-this-key-before-production-change-this-key",
            ExpirationMinutes = int.TryParse(configuration["Jwt:ExpirationMinutes"], out var minutes) ? minutes : 60
        });

        services.AddDbContext<AppDbContext>(options =>
        {
            var connectionString = configuration.GetConnectionString("DefaultConnection");
            options.UseNpgsql(connectionString);
        });

        services.AddScoped(typeof(IRepository<>), typeof(EfRepository<>));
        services.AddScoped<IUnitOfWork>(provider => provider.GetRequiredService<AppDbContext>());
        services.AddScoped<ITokenService, JwtTokenService>();
        services.AddScoped<IPasswordHasher, Sha256PasswordHasher>();
        services.AddScoped<IImportService, ExcelImportService>();
        services.AddScoped<IPdfReportService, PdfReportService>();
        services.AddScoped<DatabaseSeeder>();

        return services;
    }
}
