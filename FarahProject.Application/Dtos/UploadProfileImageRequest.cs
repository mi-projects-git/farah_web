using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace FarahProject.Application.Dtos
{
    public sealed class UploadProfileImageRequest
    {
        [Required]
        public IFormFile Image { get; set; } = null!;
    }
}
