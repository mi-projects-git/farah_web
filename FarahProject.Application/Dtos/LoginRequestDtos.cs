using System;
using System.Collections.Generic;
using System.Text;

namespace FarahProject.Application.Dtos
{
    public class LoginRequestDtos
    {
        public string Email { get; set; }
        public string Password { get; set; }
    }
    public class LoginResponseDtos
    {
        public string DisplayName { get; set; } = default!;
        public string Email { get; set; } = default!;
        public TokenResponseDto? Token { get; set; } = default!;

    }
}
