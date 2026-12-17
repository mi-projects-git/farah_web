using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Text;

namespace FarahProject.Application.contracts.Repository
{
    public interface IImageRepo
    {
        public Task<string?> SaveImageAsync(IFormFile image, string Folder);
    }
}
