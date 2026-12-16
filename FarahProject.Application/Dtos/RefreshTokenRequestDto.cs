using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace FarahProject.Application.Dtos
{
    public sealed class RefreshTokenRequestDto
    {
        [Required]
        [MaxLength(128)]
        public string RefreshToken { get; set; } = string.Empty;
    }

}
