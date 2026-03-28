using Microsoft.AspNetCore.Identity;

namespace ArenaPlay.Models;

public class ApplicationUser : IdentityUser
{
    public string FullName { get; set; } = string.Empty;
    public string? Nickname { get; set; }
    public string? Bio { get; set; }
}
