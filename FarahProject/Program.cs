using AcadmyCourses.IDentity.Inftustucture.JWT;
using FarahProject.Application;
using FarahProject.infrastructure;
using FarahProject.infrastructure.Data.Entities;
using FarahProject.infrastructure.profile;
using FarahProject.infrastructure.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.OpenApi;

namespace FarahProject.Api
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            builder.Services.AddInfrastructureServices(
              builder.Configuration);
            // Controllers
            builder.Services.AddControllers();

            // OpenAPI
            builder.Services.AddOpenApi();

          

            // Application Services
            builder.Services.AddApplicationServicesMethod();
            

            // JWT Settings
            builder.Services.Configure<JwtSettings>(
                builder.Configuration.GetSection("JwtSettings"));
            builder.Services.Configure<FileStorage>(
                builder.Configuration.GetSection("FileStorage"));
            builder.Services.Configure<GoogleSettings>(
                builder.Configuration.GetSection("GoogleSettings"));
            builder.Services.Configure<IdentityOptions>(options =>
            {
                options.Tokens.PasswordResetTokenProvider =
                    TokenOptions.DefaultEmailProvider;
            });

            // Swagger Configuration
            builder.Services.AddEndpointsApiExplorer();

            builder.Services.AddSwaggerGen(options =>
            {
                options.SwaggerDoc("v1", new()
                {
                    Title = "Farah Project API",
                    Version = "v1"
                });

                options.AddSecurityDefinition("Bearer",
                    new OpenApiSecurityScheme
                    {
                        Name = "Authorization",
                        Type = SecuritySchemeType.Http,
                        Scheme = "bearer",
                        BearerFormat = "JWT",
                        In = ParameterLocation.Header,
                        Description = "Enter your JWT token."
                    });

                options.AddSecurityRequirement(document =>
                    new OpenApiSecurityRequirement
                    {
                        [new OpenApiSecuritySchemeReference(
                            "Bearer", document)] =
                            new List<string>()
                    });
            });
            builder.Services.AddOptions<SmtpOptions>()
     .BindConfiguration(SmtpOptions.SectionName)
     .Validate(o => !string.IsNullOrWhiteSpace(o.Host),
         "Smtp:Host is missing.")
     .Validate(o => o.Port is > 0 and <= 65535,
         "Smtp:Port must be between 1 and 65535.")
     .Validate(o => !string.IsNullOrWhiteSpace(o.Username),
         "Smtp:Username is missing.")
     .Validate(o => !string.IsNullOrWhiteSpace(o.FromEmail),
         "Smtp:FromEmail is missing.")
     .Validate(o => !string.IsNullOrWhiteSpace(o.Password),
         "Smtp:Password is missing.")
     .ValidateOnStart();


            builder.Services.AddScoped<IEmailSender<ApplicationUser>, IdentityEmailSender>();
            var app = builder.Build();

            // Swagger Middleware
            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi();

                app.UseSwagger();

                app.UseSwaggerUI(options =>
                {
                    options.SwaggerEndpoint(
                        "/swagger/v1/swagger.json",
                        "Farah Project API V1");
                });
            }

            app.UseHttpsRedirection();

            app.UseAuthentication();

            app.UseAuthorization();

            app.MapControllers();
            app.UseStaticFiles();

            app.Run();
        }
    }
}