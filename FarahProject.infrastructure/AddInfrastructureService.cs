using AcadmyCourses.IDentity.Inftustucture.JWT;
using FarahProject.Application.contracts;
using FarahProject.Application.contracts.Repository;
using FarahProject.Domain.contract;
using FarahProject.infrastructure.Data.DBContext;
using FarahProject.infrastructure.Data.Entities;
using FarahProject.infrastructure.profile;
using FarahProject.infrastructure.Repository;
using FarahProject.infrastructure.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using StackExchange.Redis;
using System.Text;

namespace FarahProject.infrastructure
{
    public static class AddInfrastructureService
    {
        public static IServiceCollection AddInfrastructureServices(
            this IServiceCollection services,
            IConfiguration configuration)
        {
            var redisConnectionString = configuration.GetConnectionString("Redis")
                ?? throw new InvalidOperationException("Redis connection string is missing.");

            services.AddStackExchangeRedisCache(options =>
            {
                options.Configuration = redisConnectionString;
                options.InstanceName = "FarahProject:";
            });
            services.AddSingleton<IConnectionMultiplexer>(
                _ => ConnectionMultiplexer.Connect(redisConnectionString));

            // Database Configuration
            services.AddDbContext<ApplicationDBContext>(options =>
                options.UseSqlServer(
                    configuration.GetConnectionString("DefaultConnection")));
            services.AddScoped<IJwtCreator, JwtCreator>();
            services.AddScoped<IUserRepo, UserRepositoryImplemntation>();
            services.AddScoped<IImageRepo, ImageRepo>();
            services.AddScoped<IProductRepository, ProductRepository>();
            services.AddScoped(typeof(IRepository<>), typeof(GenericRepository<>));
            services.AddAutoMapper(option =>
            {
                option.AddProfile(new GetDataOfUserProfile());
                option.AddProfile(new FarahProject.Application.Profiles.ProductMappingProfile());
            }, typeof(GetDataOfUserProfile).Assembly);
            services.AddScoped<IUniteWork, UniteOfWork>();
            services.AddScoped<IReviewRepo, ReviewRepo>();
            services.AddScoped<ICartRepository, RedisCartRepository>();
            // Data Protection Configuration
            services.AddDataProtection();

            // Identity Configuration
            services.AddIdentityCore<ApplicationUser>(options =>
            {
                // Password Settings
                options.Password.RequireDigit = true;
                options.Password.RequireLowercase = true;
                options.Password.RequireUppercase = true;
                options.Password.RequireNonAlphanumeric = false;
                options.Password.RequiredLength = 6;

                // User Settings
                options.User.RequireUniqueEmail = true;

                // Lockout Settings
                options.Lockout.AllowedForNewUsers = true;
                options.Lockout.MaxFailedAccessAttempts = 5;
                options.Lockout.DefaultLockoutTimeSpan =
                    TimeSpan.FromMinutes(15);

                // SignIn Settings
                options.SignIn.RequireConfirmedEmail = false;
                options.SignIn.RequireConfirmedPhoneNumber = false;
            })
            .AddRoles<IdentityRole>()
            .AddEntityFrameworkStores<ApplicationDBContext>()
            .AddSignInManager()
            .AddDefaultTokenProviders();

            services.AddTransient<IEmailSender<ApplicationUser>, SmtpIdentityEmailSender>();

            var jwtSettings = configuration
                                           .GetSection("JwtSettings")
                                           .Get<JwtSettings>()
                                           ?? throw new InvalidOperationException("JWT Settings are missing.");
            services
            .AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultScheme = JwtBearerDefaults.AuthenticationScheme;
            })
            .AddJwtBearer(options =>
            {
                options.SaveToken = true;
                options.RequireHttpsMetadata = false;

                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidIssuer = jwtSettings.Issuer,
                    ValidateAudience = true,
                    ValidAudience = jwtSettings.Audience,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(
                        Encoding.UTF8.GetBytes(jwtSettings.Key)),
                    ClockSkew = TimeSpan.Zero
                };
            });
            return services;
        }
    }
}