using HU_M6.Application.Common;
using HU_M6.Application.DTOs;
using HU_M6.Application.Interfaces;
using HU_M6.Domain.Entities;

namespace HU_M6.Application.Services;

public class AuthService : IAuthService
{
    private readonly IRepository<AppUser> _users;
    private readonly IPasswordHasher _passwordHasher;
    private readonly ITokenService _tokenService;

    public AuthService(IRepository<AppUser> users, IPasswordHasher passwordHasher, ITokenService tokenService)
    {
        _users = users;
        _passwordHasher = passwordHasher;
        _tokenService = tokenService;
    }

    public async Task<Result<LoginResponse>> LoginAsync(LoginRequest request, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(request.UserName) || string.IsNullOrWhiteSpace(request.Password))
        {
            return Result<LoginResponse>.Fail("Username and password are required.");
        }

        var users = await _users.GetAllAsync(cancellationToken);
        var user = users.FirstOrDefault(x => string.Equals(x.UserName, request.UserName, StringComparison.OrdinalIgnoreCase));

        if (user is null || !user.IsActive)
        {
            return Result<LoginResponse>.Fail("Invalid credentials.");
        }

        if (!_passwordHasher.Verify(request.Password, user.PasswordHash))
        {
            return Result<LoginResponse>.Fail("Invalid credentials.");
        }

        var (token, expiresAtUtc) = _tokenService.CreateToken(user.UserName, user.Role, user.Id);
        var response = new LoginResponse
        {
            AccessToken = token,
            ExpiresAtUtc = expiresAtUtc,
            UserName = user.UserName,
            Role = user.Role
        };

        return Result<LoginResponse>.Success(response, "Login successful.");
    }
}
