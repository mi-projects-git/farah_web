using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Text;

namespace FarahProject.infrastructure.Data.Entities
{
    public class ApplicationUser :IdentityUser
    {

        public string DisplayName { get; set; } =default!;
        public bool isActive { get; set; } = true;

        public DateTime CreatedAt { get; set; }
        public string? ImageURl { get; set; }=default!;
        public   ApplicationUser()
        {
            EmailConfirmed = true;
        }
    }
}
