using Ai_Shop.Core.Entities.Identity;
using Ai_Shop.Core.Services.contract;
using Ai_Shop.Repository.Identity;
using Ai_Shop.Service;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using Microsoft.AspNetCore.Authentication.Google;


namespace Ai_Shop.APIs.Extentions
{
    public static class IdentityServicesExtension
    {
        public static IServiceCollection AddIdentityService(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddScoped<IAuthService, AuthService>();
            services.AddScoped<ITokenService, TokenService>();

            // Add Identity
            services.AddIdentity<AppUser, IdentityRole>()
                .AddDefaultTokenProviders()
                .AddEntityFrameworkStores<AppIdentityDbContext>();

            // Add JWT Authentication
            services.AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            })
            .AddJwtBearer(options =>
            {
                options.RequireHttpsMetadata = false;
                options.SaveToken = false;
                options.TokenValidationParameters = new TokenValidationParameters()
                {
                    ValidateIssuer = true,
                    ValidIssuer = configuration["JWT:ValidIssuer"],
                    ValidateAudience = true,
                    ValidAudience = configuration["JWT:ValidAudience"],
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(configuration["JWT:Key"]))
                };
            });

            //Add Google Authentication
            services.AddAuthentication(
            //    O =>
            //{
            //    O.DefaultAuthenticateScheme = GoogleDefaults.AuthenticationScheme;
            //    O.DefaultChallengeScheme = GoogleDefaults.AuthenticationScheme;
            //}
            ).AddGoogle(o =>
            {
                IConfiguration GoogleAuthSection = configuration.GetSection("Authentication:Google");
                o.ClientId = GoogleAuthSection["ClientId"];
                o.ClientSecret = GoogleAuthSection["ClientSecret"];
            });
            return services;
        }

    }
}
//public static IServiceCollection AddIdentityService(this IServiceCollection services, IConfiguration configuration)
//{
//    services.AddScoped<IAuthService, AuthService>();
//    services.AddScoped<ITokenService, TokenService>();

//    // Add Identity
//    services.AddIdentity<AppUser, IdentityRole>()
//        .AddDefaultTokenProviders()
//        .AddEntityFrameworkStores<AppIdentityDbContext>();

//    // Add JWT Authentication
//    services.AddAuthentication(options =>
//    {
//        options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
//        options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
//    })
//    .AddJwtBearer(options =>
//    {
//        options.RequireHttpsMetadata = false;
//        options.SaveToken = false;
//        options.TokenValidationParameters = new TokenValidationParameters()
//        {
//            ValidateIssuer = true,
//            ValidIssuer = configuration["JWT:ValidIssuer"],
//            ValidateAudience = true,
//            ValidAudience = configuration["JWT:ValidAudience"],
//            ValidateLifetime = true,
//            ValidateIssuerSigningKey = true,
//            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(configuration["JWT:Key"]))
//        };
//    });
//    return services;
//}
