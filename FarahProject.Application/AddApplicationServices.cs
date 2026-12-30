using FarahProject.Application.contracts.services;
using FarahProject.Application.services;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Text;

namespace FarahProject.Application
{
    public static class AddApplicationServices
    {
        public static IServiceCollection AddApplicationServicesMethod(this IServiceCollection services)
        {
            services.AddScoped<IUserService, UserServices>();
            services.AddScoped<ICategoryService, CategoryService>();
            services.AddScoped<IProductService, ProductService>();
            services.AddScoped<IReviewService, ReviewService>();
            services.AddScoped<IFavoriteService, FavoriteService>();
            services.AddScoped<IRateService, RateService>();
            services.AddScoped<ICartService, CartService>();
            return services;
        }
    }
}
