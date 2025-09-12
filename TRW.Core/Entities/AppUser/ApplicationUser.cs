using Microsoft.AspNetCore.Identity;
using TRW.Core.Enums;

namespace TRW.Core.Entities.AppUser;

public class ApplicationUser : IdentityUser
{
    public string FullName { get; set; } = null!;
    public GenderOption Gender { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.Now;
    public string? CreatedBy { get; set; }
    public DateTime? DeletedAt { get; set; }
    public string? DeletedBy { get; set; }
    public bool IsDeleted { get; set; } = false;

    public string Role { get; set; } = null!;
}
