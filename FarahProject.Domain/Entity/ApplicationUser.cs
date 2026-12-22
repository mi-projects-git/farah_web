using Microsoft.AspNetCore.Identity;

namespace FarahProject.infrastructure.Data.Entities
{
    public class ApplicationUser : IdentityUser
    {
        public string DisplayName { get; set; } = string.Empty;
        public bool isActive { get; set; } = true;
        public DateTime CreatedAt { get; set; }
        public string? ImageURl { get; set; }

        public ApplicationUser()
        {
            EmailConfirmed = true;
        }
    }
}
