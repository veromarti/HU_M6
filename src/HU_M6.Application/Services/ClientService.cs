using HU_M6.Application.Common;
using HU_M6.Application.DTOs;
using HU_M6.Application.Interfaces;
using HU_M6.Domain.Entities;

namespace HU_M6.Application.Services;

public class ClientService : IClientService
{
    private readonly IRepository<Client> _clients;
    private readonly IUnitOfWork _unitOfWork;

    public ClientService(IRepository<Client> clients, IUnitOfWork unitOfWork)
    {
        _clients = clients;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<List<ClientDto>>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var items = await _clients.GetAllAsync(cancellationToken);
        var dto = items
            .OrderBy(x => x.FullName)
            .Select(Map)
            .ToList();
        return Result<List<ClientDto>>.Success(dto);
    }

    public async Task<Result<ClientDto>> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var client = await _clients.GetByIdAsync(id, cancellationToken);
        return client is null
            ? Result<ClientDto>.Fail("Client not found.")
            : Result<ClientDto>.Success(Map(client));
    }

    public async Task<Result<ClientDto>> CreateAsync(ClientUpsertRequest request, CancellationToken cancellationToken = default)
    {
        var validation = Validate(request);
        if (!validation.IsSuccess)
        {
            return Result<ClientDto>.Fail(validation.Message);
        }

        var client = new Client
        {
            FullName = request.FullName.Trim(),
            Email = request.Email.Trim(),
            Phone = request.Phone.Trim(),
            DocumentNumber = request.DocumentNumber.Trim(),
            CreatedAt = DateTime.UtcNow
        };

        await _clients.AddAsync(client, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return Result<ClientDto>.Success(Map(client), "Client created.");
    }

    public async Task<Result<ClientDto>> UpdateAsync(int id, ClientUpsertRequest request, CancellationToken cancellationToken = default)
    {
        var validation = Validate(request);
        if (!validation.IsSuccess)
        {
            return Result<ClientDto>.Fail(validation.Message);
        }

        var client = await _clients.GetByIdAsync(id, cancellationToken);
        if (client is null)
        {
            return Result<ClientDto>.Fail("Client not found.");
        }

        client.FullName = request.FullName.Trim();
        client.Email = request.Email.Trim();
        client.Phone = request.Phone.Trim();
        client.DocumentNumber = request.DocumentNumber.Trim();
        client.UpdatedAt = DateTime.UtcNow;

        _clients.Update(client);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return Result<ClientDto>.Success(Map(client), "Client updated.");
    }

    public async Task<Result> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var client = await _clients.GetByIdAsync(id, cancellationToken);
        if (client is null)
        {
            return Result.Fail("Client not found.");
        }

        _clients.Remove(client);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return Result.Success("Client deleted.");
    }

    private static Result Validate(ClientUpsertRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.FullName))
        {
            return Result.Fail("Client full name is required.");
        }

        if (string.IsNullOrWhiteSpace(request.Email))
        {
            return Result.Fail("Client email is required.");
        }

        if (string.IsNullOrWhiteSpace(request.DocumentNumber))
        {
            return Result.Fail("Client document number is required.");
        }

        return Result.Success();
    }

    private static ClientDto Map(Client client)
        => new()
        {
            Id = client.Id,
            FullName = client.FullName,
            Email = client.Email,
            Phone = client.Phone,
            DocumentNumber = client.DocumentNumber
        };
}
