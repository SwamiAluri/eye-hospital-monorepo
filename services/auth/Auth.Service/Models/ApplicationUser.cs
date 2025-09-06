using Microsoft.AspNetCore.Identity;

namespace Auth.Service.Models
{
    public class ApplicationUser : IdentityUser
    {
        // add custom fields here (display name, tenant id, roles are handled by IdentityRole)
        public string? FullName { get; set; }
    }
}
