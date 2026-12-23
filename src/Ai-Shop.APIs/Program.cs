using Ai_Shop.APIs.Extentions;
using Ai_Shop.APIs.Helpers;
using Ai_Shop.APIs.Middlewares;
using Ai_Shop.APIs.Settings;
using Ai_Shop.Core.Entities.Identity;
using Ai_Shop.Core.Services.contract;
using Ai_Shop.Repository.Data;
using Ai_Shop.Repository.Identity;
using Microsoft.AspNetCore.Authentication.Google;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Routing;
using Microsoft.EntityFrameworkCore;
using StackExchange.Redis;
using System.Configuration;
using System.Text.Json.Serialization;


namespace Ai_Shop.APIs
{
    public class Program
    {
        public static  async  Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);
         
           

            #region configure-Services
            // Add services to the container.

            builder.Services.AddControllers();
            builder.Services.AddSwaggerService();
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();



            //Allow Dependency Injection For StoreContext 
            builder.Services.AddDbContext<StoreContext>(options =>
            {
                options.UseLazyLoadingProxies().UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
            });
            //
            builder.Services.AddDbContext<AppIdentityDbContext>(options =>
            {
               options.UseSqlServer(builder.Configuration.GetConnectionString("IdentityConnection"));
            });
            //Extentions Services
            builder.Services.AddSingleton<IConnectionMultiplexer>(Options =>
            {
                var Connection = builder.Configuration.GetConnectionString("RedisConnection");
                return ConnectionMultiplexer.Connect(Connection);
            });
            builder.Services.AddApplicationServices();
            builder.Services.AddIdentityService(builder.Configuration);
            builder.Services.Configure<MailSetting>(builder.Configuration.GetSection("MailSettings"));
            builder.Services.AddTransient<IEmailService, EmailService>();
            builder.Services.Configure<AppSettings>(builder.Configuration.GetSection("ApiBaseUrl"));
            //builder.Services.AddAuthentication(O =>
            //{
            //    O.DefaultAuthenticateScheme = GoogleDefaults.AuthenticationScheme;
            //    O.DefaultChallengeScheme = GoogleDefaults.AuthenticationScheme;
            //});
            //{
            //    IConfigurationSection GoogleAuthSection = builder.Configuration.GetSection("Authentication:Google");
            //    o.ClientId = GoogleAuthSection["ClientId"];
            //    o.ClientSecret = GoogleAuthSection["ClientSecret"];
            //});
            #endregion

            var app = builder.Build();

            #region Update-Database
            //Update-DateBase => in background Create object From StoreContext => Object.MigrateAsync()
            // I need Object from store Context so I Ask CLR for Creating Object from StoreContext Explictitly 
            // After Build[After Allow Dependency Injection For StoreSontext]
            // app inside it Configure servicesed 

            using var scope = app.Services.CreateScope(); //Create Scope For Services This Scope has a Peroid of time and need to dispose => using 

            var services = scope.ServiceProvider; //services that allow for them Dependecy Injection 

            var _dbContext = services.GetRequiredService<StoreContext>(); //Ask CLR for creating Object from StoreContext Explicitly  

            var _LoggerFactory = services.GetRequiredService<ILoggerFactory>(); //Ask CLR for creating Object from LoggerFactory Explicitly

            try
            {
               await _dbContext.Database.MigrateAsync(); // Update Db

                var IdentityDbContext = services.GetRequiredService<AppIdentityDbContext>();
                await IdentityDbContext.Database.MigrateAsync();
                var UserManager = services.GetRequiredService<UserManager<AppUser>>();
                await AppIdentityDbContextSeed.SeedUserAsync(UserManager);
                // After Apply Migrations => Seeding
                await StoreContextSeed.SeedAsync(_dbContext);
            }
            catch (Exception ex)
            {

                var logger = _LoggerFactory.CreateLogger<Program>();

                logger.LogError(ex, "An Error Has been Occured when Appling Migration");
            }
            #endregion

            #region Configure-kestrel-MiddleWares
            // Configure the HTTP request pipeline.
            app.UseMiddleware<ExceptionMiddleware>();

            if (app.Environment.IsDevelopment())
            {
                app.UseSwaggerMiddlewares();
            }
            app.UseStatusCodePagesWithRedirects("/errors/{0}");//Handle NotFound EndPoint
            app.UseHttpsRedirection();
            app.UseStaticFiles();
            app.UseAuthentication();
            app.UseAuthorization();
            app.MapControllers();

            
            app.Run(); 
            #endregion
        }
    }
}