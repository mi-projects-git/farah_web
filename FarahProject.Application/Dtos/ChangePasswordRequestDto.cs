using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace FarahProject.Application.Dtos
{
    public sealed class ChangePasswordRequestDto
    {
        [Required]
        public required string CurrentPassword { get; init; }

        [Required]
        public required string NewPassword { get; init; }
    }
}
