using Microsoft.AspNetCore.Identity;

namespace cbre_api.Models;

public class ApplicationUser : IdentityUser
{
    public string? FullName { get; set; }
}