using AutoMapper;
using FarahProject.Application.Dtos;
using FarahProject.infrastructure.Data.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace FarahProject.infrastructure.profile
{
    public class GetDataOfUserProfile : Profile
    {
        public GetDataOfUserProfile()
       {
            CreateMap<ApplicationUser, GetProfileDataDto>()
                .ForMember(dest=>dest.DisplayName , opt => opt.MapFrom(src => src.DisplayName))
                .ForMember(dest=>dest.Email , opt => opt.MapFrom(src => src.Email))
                .ForMember(dest=>dest.UserName , opt => opt.MapFrom(src => src.UserName))
                .ForMember(dest=>dest.PhoneNumber, opt => opt.MapFrom(src => src.PhoneNumber))
                .ForMember(dest=>dest.ImageUrl , opt => opt.MapFrom<ImageResolver>()).ReverseMap();
         }

    }
}
