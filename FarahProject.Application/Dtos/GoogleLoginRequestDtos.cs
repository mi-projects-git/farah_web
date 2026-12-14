using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace FarahProject.Application.Dtos
{
    public class GoogleLoginRequestDtos
    {
        [Required]
        public string IdToken { get; set; } = string.Empty;
    }
}
