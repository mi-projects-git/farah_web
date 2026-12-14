using System;
using System.Collections.Generic;
using System.Text;

namespace FarahProject.Application.Dtos
{
    public class UserResponseDtos
    {
        public string DisplayName { get; set; } = default!;
        public string Token { get; set; } = default!;
        public string Email { get; set; } = default!;
    }
}
