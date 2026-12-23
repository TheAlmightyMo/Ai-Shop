using Ai_Shop.Core.Entities.Product_Aggregate;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ai_Shop.Core.Services.contract
{
    public interface ILogoService
    {
        public Task<Logo?> CreateLogo(string Name, IFormFile PictureUrl, decimal Cost, int Quantity);
        public Task<Logo?> UpdateLogo(int Id, string Name, IFormFile? PictureUrl, decimal Cost, int Quantity);
        public Task<bool> DeleteLogo(int Id);
    }
}
