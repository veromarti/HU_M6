using System.Globalization;
using ClosedXML.Excel;
using HU_M6.Application.Common;
using HU_M6.Application.DTOs;
using HU_M6.Application.Interfaces;
using HU_M6.Domain.Entities;
using HU_M6.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace HU_M6.Infrastructure.Services;

public class ExcelImportService : IImportService
{
    private readonly IRepository<Product> _products;
    private readonly IRepository<Client> _clients;
    private readonly IRepository<Sale> _sales;
    private readonly IRepository<ImportLog> _importLogs;
    private readonly IUnitOfWork _unitOfWork;

    public ExcelImportService(
        IRepository<Product> products,
        IRepository<Client> clients,
        IRepository<Sale> sales,
        IRepository<ImportLog> importLogs,
        IUnitOfWork unitOfWork)
    {
        _products = products;
        _clients = clients;
        _sales = sales;
        _importLogs = importLogs;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<ImportResultDto>> ImportExcelAsync(Stream fileStream, string fileName, CancellationToken cancellationToken = default)
    {
        var result = new ImportResultDto();
        var errors = new List<string>();

        using var workbook = new XLWorkbook(fileStream);
        var worksheet = workbook.Worksheets.FirstOrDefault();

        if (worksheet is null || worksheet.FirstRowUsed() is null)
        {
            return Result<ImportResultDto>.Fail("The Excel file is empty.");
        }

        var headers = ReadHeaders(worksheet);
        if (headers.Count == 0)
        {
            return Result<ImportResultDto>.Fail("The first row must contain headers.");
        }

        var products = await _products.GetAllAsync(cancellationToken);
        var clients = await _clients.GetAllAsync(cancellationToken);

        var saleRows = new List<(int RowNumber, Sale Sale)>();

        foreach (var row in worksheet.RowsUsed().Skip(1))
        {
            var rowNumber = row.RowNumber();
            var entityType = GetValue(row, headers, "Entity");

            if (string.IsNullOrWhiteSpace(entityType))
            {
                errors.Add($"Row {rowNumber}: Entity is required.");
                continue;
            }

            switch (entityType.Trim().ToLowerInvariant())
            {
                case "product":
                    {
                        var name = GetValue(row, headers, "Name");
                        var description = GetValue(row, headers, "Description");
                        var priceText = GetValue(row, headers, "Price");
                        var stockText = GetValue(row, headers, "Stock");

                        if (string.IsNullOrWhiteSpace(name) ||
                            !TryParseDecimal(priceText, out var price) ||
                            !int.TryParse(stockText, out var stock))
                        {
                            errors.Add($"Row {rowNumber}: invalid product data.");
                            continue;
                        }

                        var product = new Product
                        {
                            Name = name.Trim(),
                            Description = description.Trim(),
                            Price = price,
                            Stock = stock
                        };

                        await _products.AddAsync(product, cancellationToken);
                        products.Add(product);
                        result.ImportedProducts++;
                        break;
                    }

                case "client":
                    {
                        var fullName = GetValue(row, headers, "FullName");
                        var email = GetValue(row, headers, "Email");
                        var phone = GetValue(row, headers, "Phone");
                        var documentNumber = GetValue(row, headers, "DocumentNumber");

                        if (string.IsNullOrWhiteSpace(fullName) ||
                            string.IsNullOrWhiteSpace(email) ||
                            string.IsNullOrWhiteSpace(documentNumber))
                        {
                            errors.Add($"Row {rowNumber}: invalid client data.");
                            continue;
                        }

                        var client = new Client
                        {
                            FullName = fullName.Trim(),
                            Email = email.Trim(),
                            Phone = phone.Trim(),
                            DocumentNumber = documentNumber.Trim()
                        };

                        await _clients.AddAsync(client, cancellationToken);
                        clients.Add(client);
                        result.ImportedClients++;
                        break;
                    }

                case "sale":
                    {
                        var clientDocument = GetValue(row, headers, "ClientDocumentNumber");
                        var productName = GetValue(row, headers, "ProductName");
                        var quantityText = GetValue(row, headers, "Quantity");
                        var saleDateText = GetValue(row, headers, "SaleDate");

                        if (string.IsNullOrWhiteSpace(clientDocument) ||
                            string.IsNullOrWhiteSpace(productName) ||
                            !int.TryParse(quantityText, out var quantity) ||
                            quantity <= 0)
                        {
                            errors.Add($"Row {rowNumber}: invalid sale data.");
                            continue;
                        }

                        var client = clients.FirstOrDefault(x => string.Equals(x.DocumentNumber, clientDocument.Trim(), StringComparison.OrdinalIgnoreCase));
                        var product = products.FirstOrDefault(x => string.Equals(x.Name, productName.Trim(), StringComparison.OrdinalIgnoreCase));

                        if (client is null)
                        {
                            errors.Add($"Row {rowNumber}: client {clientDocument} was not found.");
                            continue;
                        }

                        if (product is null)
                        {
                            errors.Add($"Row {rowNumber}: product {productName} was not found.");
                            continue;
                        }

                        if (product.Stock < quantity)
                        {
                            errors.Add($"Row {rowNumber}: not enough stock for {product.Name}.");
                            continue;
                        }

                        var sale = new Sale
                        {
                            ClientId = client.Id,
                            Client = client,
                            SaleDate = DateTime.TryParse(saleDateText, out var saleDate) ? saleDate : DateTime.UtcNow
                        };

                        sale.Items.Add(new SaleItem
                        {
                            ProductId = product.Id,
                            Product = product,
                            Quantity = quantity,
                            UnitPrice = product.Price,
                            LineTotal = product.Price * quantity
                        });
                        sale.Total = sale.Items.Sum(x => x.LineTotal);

                        product.Stock -= quantity;
                        _products.Update(product);

                        await _sales.AddAsync(sale, cancellationToken);
                        saleRows.Add((rowNumber, sale));
                        result.ImportedSales++;
                        break;
                    }

                default:
                    errors.Add($"Row {rowNumber}: unknown entity '{entityType}'.");
                    break;
            }
        }

        result.ErrorCount = errors.Count;
        result.Errors = errors;

        await _importLogs.AddAsync(new ImportLog
        {
            FileName = fileName,
            ImportedAt = DateTime.UtcNow,
            ImportedProducts = result.ImportedProducts,
            ImportedClients = result.ImportedClients,
            ImportedSales = result.ImportedSales,
            ErrorCount = result.ErrorCount,
            Details = string.Join(Environment.NewLine, errors)
        }, cancellationToken);

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        if (result.ErrorCount > 0)
        {
            return Result<ImportResultDto>.Success(result, "Import completed with some errors.");
        }

        return Result<ImportResultDto>.Success(result, "Import completed.");
    }

    private static Dictionary<string, int> ReadHeaders(IXLWorksheet worksheet)
    {
        var firstRow = worksheet.FirstRowUsed();
        if (firstRow is null)
        {
            return new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
        }

        var headers = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
        foreach (var cell in firstRow.CellsUsed())
        {
            var key = cell.GetString().Trim();
            if (!string.IsNullOrWhiteSpace(key) && !headers.ContainsKey(key))
            {
                headers[key] = cell.Address.ColumnNumber;
            }
        }

        return headers;
    }

    private static string GetValue(IXLRow row, IReadOnlyDictionary<string, int> headers, string columnName)
    {
        return headers.TryGetValue(columnName, out var column)
            ? row.Cell(column).GetString().Trim()
            : string.Empty;
    }

    private static bool TryParseDecimal(string? value, out decimal result)
        => decimal.TryParse(value, NumberStyles.Any, CultureInfo.InvariantCulture, out result)
           || decimal.TryParse(value, NumberStyles.Any, CultureInfo.CurrentCulture, out result);
}
