using AutoMapper;
using FarahProject.Application.Dtos;
using FarahProject.infrastructure.Data.Entities;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Text;

namespace FarahProject.infrastructure.profile
{
    public class ImageResolver(IOptions<FileStorage> option) : IValueResolver<ApplicationUser, GetProfileDataDto, string>
    {
        public string Resolve(ApplicationUser source, GetProfileDataDto destination, string destMember, ResolutionContext context)
        {
            if (string.IsNullOrWhiteSpace(source.ImageURl)) return null;
            var BaseUrl = option.Value.PublicBaseUrl.TrimEnd('/');
            var path = source.ImageURl.TrimStart('/');
            return $"{BaseUrl}/{path}";
        }

    }


    public class FileStorage
    {
        public string PublicBaseUrl { get; set; } = default!;
    }
}
