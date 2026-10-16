using Microsoft.AspNetCore.Identity;

namespace StudentManagementv1.Infrastructure.Persistence.Identity
{
    public class ApplicationUser : IdentityUser
    {
        public bool IsActive { get; set; } = true;
    }
}