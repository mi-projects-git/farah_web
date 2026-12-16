using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace FarahProject.Application.Dtos
{
    public sealed class ForgotPasswordRequestDto
    {
       
        public  string Email { get;  set; } =string.Empty;
    }
}
