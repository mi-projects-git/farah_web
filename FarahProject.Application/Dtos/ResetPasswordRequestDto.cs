using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace FarahProject.Application.Dtos
{
    public sealed class ResetPasswordRequestDto
    {
        [Required]
        public required string Email { get; init; }

        [Required, MaxLength(4096)]
        public required string Code { get; init; }

        [Required]
        public required string NewPassword { get; init; }
    }
}
