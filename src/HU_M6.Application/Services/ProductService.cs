using HU_M6.Application.Common;
using HU_M6.Application.DTOs;
using HU_M6.Application.Interfaces;
using HU_M6.Domain.Entities;

namespace HU_M6.Application.Services;

public class ProductService : IProductService
{
    private readonly IRepository<Product> _products;
    private readonly IUnitOfWork _unitOfWork;

    public ProductService(IRepository<Product> products, IUnitOfWork unitOfWork)
    {
        _products = products;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<List<ProductDto>>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var items = await _products.GetAllAsync(cancellationToken);
        var dto = items
            .OrderBy(x => x.Name)
            .Select(Map)
            .ToList();
        return Result<List<ProductDto>>.Success(dto);
    }

    public async Task<Result<ProductDto>> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var product = await _products.GetByIdAsync(id, cancellationToken);
        return product is null
            ? Result<ProductDto>.Fail("Product not found.")
            : Result<ProductDto>.Success(Map(product));
    }

    public async Task<Result<ProductDto>> CreateAsync(ProductUpsertRequest request, CancellationToken cancellationToken = default)
    {
        var validation = Validate(request);
        if (!validation.IsSuccess)
        {
            return Result<ProductDto>.Fail(validation.Message);
        }

        var product = new Product
        {
            Name = request.Name.Trim(),
            Description = request.Description?.Trim() ?? string.Empty,
            Price = request.Price,
            Stock = request.Stock,
            CreatedAt = DateTime.UtcNow
        };

        await _products.AddAsync(product, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return Result<ProductDto>.Success(Map(product), "Product created.");
    }

    public async Task<Result<ProductDto>> UpdateAsync(int id, ProductUpsertRequest request, CancellationToken cancellationToken = default)
    {
        var validation = Validate(request);
        if (!validation.IsSuccess)
        {
            return Result<ProductDto>.Fail(validation.Message);
        }

        var product = await _products.GetByIdAsync(id, cancellationToken);
        if (product is null)
        {
            return Result<ProductDto>.Fail("Product not found.");
        }

        product.Name = request.Name.Trim();
        product.Description = request.Description?.Trim() ?? string.Empty;
        product.Price = request.Price;
        product.Stock = request.Stock;
        product.UpdatedAt = DateTime.UtcNow;

        _products.Update(product);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return Result<ProductDto>.Success(Map(product), "Product updated.");
    }

    public async Task<Result> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var product = await _products.GetByIdAsync(id, cancellationToken);
        if (product is null)
        {
            return Result.Fail("Product not found.");
        }

        _products.Remove(product);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return Result.Success("Product deleted.");
    }

    private static Result Validate(ProductUpsertRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Name))
        {
            return Result.Fail("Product name is required.");
        }

        if (request.Price < 0)
        {
            return Result.Fail("Price cannot be negative.");
        }

        if (request.Stock < 0)
        {
            return Result.Fail("Stock cannot be negative.");
        }

        return Result.Success();
    }

    private static ProductDto Map(Product product)
        => new()
        {
            Id = product.Id,
            Name = product.Name,
            Description = product.Description,
            Price = product.Price,
            Stock = product.Stock
        };
}
