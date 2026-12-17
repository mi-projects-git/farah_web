using System.ComponentModel.DataAnnotations;

namespace FarahProject.Application.Dtos
{
    public sealed class UpdateProfileRequestDto
    {
        public string? DisplayName { get; set; }

        public string? UserName { get; set; }

        [EmailAddress]
        public string? Email { get; set; }

        [Phone]
        public string? PhoneNumber { get; set; }
    }
}
