using System;
using System.Collections.Generic;
using System.Text;

namespace FarahProject.Application.Dtos
{
    public class GetProfileDataDto
    {
        public string  DisplayName  { get; set; } = string.Empty;
        public string Email { get; set; } = default!;
        public string UserName { get; set; } = default!;
        public string PhoneNumber { get; set; } = default!;
        public string ImageUrl { get; set; } = default!;
    }
}
