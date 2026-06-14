using HU_M6.Application.DTOs;
using HU_M6.Application.Interfaces;
using HU_M6.Application.Services;
using HU_M6.Domain.Entities;

namespace HU_M6.Tests;

public class ServiceTests
{
    [Fact]
    public async Task ProductService_CreateAsync_ShouldCreateProduct()
    {
        var products = new FakeRepository<Product>();
        var service = new ProductService(products, new FakeUnitOfWork());

        var result = await service.CreateAsync(new ProductUpsertRequest
        {
            Name = "Laptop",
            Description = "Work laptop",
            Price = 1200,
            Stock = 5
        });

        Assert.True(result.IsSuccess);
        Assert.Equal("Laptop", result.Data!.Name);
        Assert.Single(await products.GetAllAsync());
    }

    [Fact]
    public async Task SaleService_CreateAsync_ShouldReduceStockAndCalculateTotal()
    {
        var products = new FakeRepository<Product>(new[]
        {
            new Product { Id = 1, Name = "Mouse", Price = 50, Stock = 10 }
        });
        var clients = new FakeRepository<Client>(new[]
        {
            new Client { Id = 1, FullName = "Ana Perez", Email = "ana@example.com", DocumentNumber = "1001" }
        });
        var sales = new FakeRepository<Sale>();
        var service = new SaleService(sales, clients, products, new FakeUnitOfWork());

        var result = await service.CreateAsync(new SaleCreateRequest
        {
            ClientId = 1,
            Items = new List<SaleItemRequest>
            {
                new() { ProductId = 1, Quantity = 2 }
            }
        });

        Assert.True(result.IsSuccess);
        Assert.Equal(100, result.Data!.Total);

        var storedProduct = await products.GetByIdAsync(1);
        Assert.Equal(8, storedProduct!.Stock);
    }

    [Fact]
    public async Task AuthService_LoginAsync_ShouldReturnToken()
    {
        var hasher = new Sha256HasherForTests();
        var users = new FakeRepository<AppUser>(new[]
        {
            new AppUser
            {
                Id = 1,
                UserName = "admin",
                Role = "Admin",
                PasswordHash = hasher.Hash("Admin123*"),
                IsActive = true
            }
        });

        var service = new AuthService(users, hasher, new FakeTokenService());

        var result = await service.LoginAsync(new LoginRequest
        {
            UserName = "admin",
            Password = "Admin123*"
        });

        Assert.True(result.IsSuccess);
        Assert.NotEmpty(result.Data!.AccessToken);
        Assert.Equal("admin", result.Data.UserName);
    }

    private class FakeUnitOfWork : IUnitOfWork
    {
        public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
            => Task.FromResult(1);
    }

    private class FakeTokenService : ITokenService
    {
        public (string Token, DateTime ExpiresAtUtc) CreateToken(string userName, string role, int userId)
            => ($"token-{userName}-{role}-{userId}", DateTime.UtcNow.AddHours(1));
    }

    private class Sha256HasherForTests : IPasswordHasher
    {
        private const string Salt = "HU_M6-static-salt";

        public string Hash(string password)
        {
            var bytes = System.Text.Encoding.UTF8.GetBytes(Salt + password);
            var hash = System.Security.Cryptography.SHA256.HashData(bytes);
            return Convert.ToBase64String(hash);
        }

        public bool Verify(string password, string hash)
            => string.Equals(Hash(password), hash, StringComparison.Ordinal);
    }

    private class FakeRepository<T> : IRepository<T> where T : class
    {
        private readonly List<T> _items = new();

        public FakeRepository()
        {
        }

        public FakeRepository(IEnumerable<T> seed)
        {
            _items.AddRange(seed);
        }

        public Task<List<T>> GetAllAsync(CancellationToken cancellationToken = default)
            => Task.FromResult(_items.ToList());

        public Task<T?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            var item = _items.FirstOrDefault(x => GetId(x) == id);
            return Task.FromResult(item);
        }

        public Task AddAsync(T entity, CancellationToken cancellationToken = default)
        {
            var currentId = GetId(entity);
            if (currentId == 0)
            {
                SetId(entity, _items.Count == 0 ? 1 : _items.Max(x => GetId(x)) + 1);
            }

            _items.Add(entity);
            return Task.CompletedTask;
        }

        public void Update(T entity)
        {
        }

        public void Remove(T entity)
        {
            _items.Remove(entity);
        }

        private static int GetId(T entity)
            => (int)(entity!.GetType().GetProperty("Id")!.GetValue(entity)!);

        private static void SetId(T entity, int value)
            => entity!.GetType().GetProperty("Id")!.SetValue(entity, value);
    }
}
