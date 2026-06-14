using HU_M6.Domain.Common;

namespace HU_M6.Domain.Entities;

public class AppUser : EntityBase
{
    public string UserName { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public string Role { get; set; } = "User";
    public bool IsActive { get; set; } = true;
}
