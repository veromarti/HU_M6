using HU_M6.Domain.Entities;
using HU_M6.Application.Interfaces;
using HU_M6.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace HU_M6.Infrastructure.Seeding;

public class DatabaseSeeder
{
    private readonly AppDbContext _dbContext;
    private readonly IPasswordHasher _passwordHasher;

    public DatabaseSeeder(AppDbContext dbContext, IPasswordHasher passwordHasher)
    {
        _dbContext = dbContext;
        _passwordHasher = passwordHasher;
    }

    public async Task SeedAsync(CancellationToken cancellationToken = default)
    {
        await _dbContext.Database.EnsureCreatedAsync(cancellationToken);

        if (!await _dbContext.Users.AnyAsync(cancellationToken))
        {
            _dbContext.Users.Add(new AppUser
            {
                UserName = "admin",
                Role = "Admin",
                PasswordHash = _passwordHasher.Hash("Admin123*"),
                IsActive = true
            });
        }

        if (!await _dbContext.Products.AnyAsync(cancellationToken))
        {
            _dbContext.Products.AddRange(
                new Product { Name = "Notebook", Description = "Sample product", Price = 2500, Stock = 10 },
                new Product { Name = "Mouse", Description = "Sample product", Price = 80, Stock = 25 },
                new Product { Name = "Keyboard", Description = "Sample product", Price = 150, Stock = 15 });
        }

        if (!await _dbContext.Clients.AnyAsync(cancellationToken))
        {
            _dbContext.Clients.AddRange(
                new Client { FullName = "Ana Perez", Email = "ana@example.com", Phone = "3001112222", DocumentNumber = "1001" },
                new Client { FullName = "Carlos Gomez", Email = "carlos@example.com", Phone = "3003334444", DocumentNumber = "1002" });
        }

        await _dbContext.SaveChangesAsync(cancellationToken);
    }
}
