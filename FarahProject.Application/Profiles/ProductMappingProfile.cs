using AutoMapper;
using FarahProject.Application.Dtos;
using FarahProject.Domain.Entity;
using FarahProject.infrastructure.Data.Entities;

namespace FarahProject.Application.Profiles
{
    public class ProductMappingProfile : Profile
    {
        public ProductMappingProfile()
        {
            CreateMap<Product, ProductWithReviewsDto>();

            CreateMap<Review, ProductReviewDto>()
                .ForMember(destination => destination.ProductId,
                    options => options.MapFrom(source => source.productID))
                .ForMember(destination => destination.UserId,
                    options => options.MapFrom(source => source.userID))
                .ForMember(destination => destination.ReviewerDisplayName,
                    options => options.MapFrom(source => source.user.DisplayName))
                .ForMember(destination => destination.ReviewerImageUrl,
                    options => options.MapFrom(source => source.user.ImageURl));
        }
    }
}
