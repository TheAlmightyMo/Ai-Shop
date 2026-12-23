using Ai_Shop.Core.Entities.Identity;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ai_Shop.Core.Services.contract
{
    public interface ITokenService
    {
        Task <string> CreateTokenAsync (AppUser User , UserManager<AppUser> userManager);
    }
}
