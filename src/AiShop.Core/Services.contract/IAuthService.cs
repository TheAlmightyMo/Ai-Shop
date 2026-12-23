using Ai_Shop.Core.Model;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ai_Shop.Core.Services.contract
{
    public interface IAuthService
    {
        Task<string> AddRoleAsync(AddRoleModel model);
    }
}
