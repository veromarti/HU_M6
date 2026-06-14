using HU_M6.Application.Interfaces;
using HU_M6.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace HU_M6.Infrastructure.Persistence;

public class EfRepository<T> : IRepository<T> where T : class
{
    private readonly AppDbContext _dbContext;
    private readonly DbSet<T> _set;

    public EfRepository(AppDbContext dbContext)
    {
        _dbContext = dbContext;
        _set = dbContext.Set<T>();
    }

    public async Task<List<T>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        if (typeof(T) == typeof(Sale))
        {
            var sales = await _dbContext.Set<Sale>()
                .Include(x => x.Client)
                .Include(x => x.Items)
                    .ThenInclude(x => x.Product)
                .ToListAsync(cancellationToken);

            return sales.Cast<T>().ToList();
        }

        return await _set.ToListAsync(cancellationToken);
    }

    public async Task<T?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        if (typeof(T) == typeof(Sale))
        {
            var sale = await _dbContext.Set<Sale>()
                .Include(x => x.Client)
                .Include(x => x.Items)
                    .ThenInclude(x => x.Product)
                .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

            return sale as T;
        }

        return await _set.FindAsync([id], cancellationToken);
    }

    public async Task AddAsync(T entity, CancellationToken cancellationToken = default)
        => await _set.AddAsync(entity, cancellationToken);

    public void Update(T entity) => _set.Update(entity);

    public void Remove(T entity) => _set.Remove(entity);
}
