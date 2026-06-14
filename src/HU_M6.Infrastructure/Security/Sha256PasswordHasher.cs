using System.Security.Cryptography;
using System.Text;
using HU_M6.Application.Interfaces;

namespace HU_M6.Infrastructure.Security;

public class Sha256PasswordHasher : IPasswordHasher
{
    private const string Salt = "HU_M6-static-salt";

    public string Hash(string password)
    {
        var bytes = Encoding.UTF8.GetBytes(Salt + password);
        var hash = SHA256.HashData(bytes);
        return Convert.ToBase64String(hash);
    }

    public bool Verify(string password, string hash)
        => string.Equals(Hash(password), hash, StringComparison.Ordinal);
}
