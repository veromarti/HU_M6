using HU_M6.Application.Common;
using HU_M6.Application.DTOs;
using HU_M6.Application.Interfaces;
using HU_M6.Domain.Entities;

namespace HU_M6.Application.Services;

public class SaleService : ISaleService
{
    private readonly IRepository<Sale> _sales;
    private readonly IRepository<Client> _clients;
    private readonly IRepository<Product> _products;
    private readonly IUnitOfWork _unitOfWork;

    public SaleService(
        IRepository<Sale> sales,
        IRepository<Client> clients,
        IRepository<Product> products,
        IUnitOfWork unitOfWork)
    {
        _sales = sales;
        _clients = clients;
        _products = products;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<List<SaleDto>>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var sales = await _sales.GetAllAsync(cancellationToken);
        var dto = sales
            .OrderByDescending(x => x.SaleDate)
            .Select(Map)
            .ToList();
        return Result<List<SaleDto>>.Success(dto);
    }

    public async Task<Result<SaleDto>> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var sale = await _sales.GetByIdAsync(id, cancellationToken);
        return sale is null
            ? Result<SaleDto>.Fail("Sale not found.")
            : Result<SaleDto>.Success(Map(sale));
    }

    public async Task<Result<SaleDto>> CreateAsync(SaleCreateRequest request, CancellationToken cancellationToken = default)
    {
        if (request.Items is null || request.Items.Count == 0)
        {
            return Result<SaleDto>.Fail("At least one sale item is required.");
        }

        var client = await _clients.GetByIdAsync(request.ClientId, cancellationToken);
        if (client is null)
        {
            return Result<SaleDto>.Fail("Client not found.");
        }

        var groupedItems = request.Items
            .Where(x => x.Quantity > 0)
            .GroupBy(x => x.ProductId)
            .Select(group => new SaleItemRequest
            {
                ProductId = group.Key,
                Quantity = group.Sum(x => x.Quantity)
            })
            .ToList();

        if (groupedItems.Count == 0)
        {
            return Result<SaleDto>.Fail("Sale items must have quantity greater than zero.");
        }

        var sale = new Sale
        {
            ClientId = client.Id,
            SaleDate = request.SaleDate == default ? DateTime.UtcNow : request.SaleDate,
            Client = client
        };

        decimal total = 0;
        foreach (var item in groupedItems)
        {
            var product = await _products.GetByIdAsync(item.ProductId, cancellationToken);
            if (product is null)
            {
                return Result<SaleDto>.Fail($"Product {item.ProductId} was not found.");
            }

            if (product.Stock < item.Quantity)
            {
                return Result<SaleDto>.Fail($"Not enough stock for product {product.Name}.");
            }

            var lineTotal = product.Price * item.Quantity;
            total += lineTotal;
            product.Stock -= item.Quantity;
            product.UpdatedAt = DateTime.UtcNow;
            _products.Update(product);

            sale.Items.Add(new SaleItem
            {
                ProductId = product.Id,
                Product = product,
                Quantity = item.Quantity,
                UnitPrice = product.Price,
                LineTotal = lineTotal
            });
        }

        sale.Total = total;

        await _sales.AddAsync(sale, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return Result<SaleDto>.Success(Map(sale), "Sale created.");
    }

    private static SaleDto Map(Sale sale)
        => new()
        {
            Id = sale.Id,
            ClientId = sale.ClientId,
            ClientName = sale.Client?.FullName ?? string.Empty,
            SaleDate = sale.SaleDate,
            Total = sale.Total,
            Items = sale.Items.Select(item => new SaleItemDto
            {
                ProductId = item.ProductId,
                ProductName = item.Product?.Name ?? string.Empty,
                Quantity = item.Quantity,
                UnitPrice = item.UnitPrice,
                LineTotal = item.LineTotal
            }).ToList()
        };
}
