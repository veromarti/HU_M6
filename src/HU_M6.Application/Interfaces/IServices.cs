using HU_M6.Application.Common;
using HU_M6.Application.DTOs;

namespace HU_M6.Application.Interfaces;

public interface ITokenService
{
    (string Token, DateTime ExpiresAtUtc) CreateToken(string userName, string role, int userId);
}

public interface IPasswordHasher
{
    string Hash(string password);
    bool Verify(string password, string hash);
}

public interface IAuthService
{
    Task<Result<LoginResponse>> LoginAsync(LoginRequest request, CancellationToken cancellationToken = default);
}

public interface IProductService
{
    Task<Result<List<ProductDto>>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<Result<ProductDto>> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<Result<ProductDto>> CreateAsync(ProductUpsertRequest request, CancellationToken cancellationToken = default);
    Task<Result<ProductDto>> UpdateAsync(int id, ProductUpsertRequest request, CancellationToken cancellationToken = default);
    Task<Result> DeleteAsync(int id, CancellationToken cancellationToken = default);
}

public interface IClientService
{
    Task<Result<List<ClientDto>>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<Result<ClientDto>> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<Result<ClientDto>> CreateAsync(ClientUpsertRequest request, CancellationToken cancellationToken = default);
    Task<Result<ClientDto>> UpdateAsync(int id, ClientUpsertRequest request, CancellationToken cancellationToken = default);
    Task<Result> DeleteAsync(int id, CancellationToken cancellationToken = default);
}

public interface ISaleService
{
    Task<Result<List<SaleDto>>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<Result<SaleDto>> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<Result<SaleDto>> CreateAsync(SaleCreateRequest request, CancellationToken cancellationToken = default);
}

public interface IImportService
{
    Task<Result<ImportResultDto>> ImportExcelAsync(Stream fileStream, string fileName, CancellationToken cancellationToken = default);
}

public interface IPdfReportService
{
    byte[] CreateSalesReportPdf(IEnumerable<HU_M6.Domain.Entities.Sale> sales);
}
