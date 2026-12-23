using Ai_Shop.Core.Entities.Identity;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ai_Shop.Repository.Identity
{
    public static class AppIdentityDbContextSeed
    {
        public static async Task SeedUserAsync(UserManager<AppUser>userManager)
        {
            if(!userManager.Users.Any())
            {
                var User = new AppUser()
                {
                    DisplayName = "Admin1",
                    Email = "Admin@gmail.com",
                    UserName = "Admin",
                    PhoneNumber = "01234567891"
                };
                await userManager.CreateAsync(User, "Pa$$w0rd");
            }
        }
    }
}
