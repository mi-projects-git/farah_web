using FarahProject.Application.contracts.services;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Text;

namespace FarahProject.Application.services
{
    public static class AddApplicationServices
    {
        public static IServiceCollection AddApplicationServicesMethod(this IServiceCollection services)
        {
            services.AddScoped<IUserService, UserServices>();
            return services;
        }
    }
}
