using Ai_Shop.Core;
using Ai_Shop.Core.Entities.Product_Aggregate;
using Ai_Shop.Core.Services.contract;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ai_Shop.Service
{
    public class LogoService : ILogoService
    {
        private readonly IUnitOfWork _unitOfWork;

        public LogoService(IUnitOfWork unitOfWork )
        {
            _unitOfWork = unitOfWork;
        }
        #region Create-Logo
        public async Task<Logo?> CreateLogo(string Name, IFormFile PictureUrl, decimal Cost, int Quantity)
        {
                string uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot\\images", "Logo");
                string uniqueFileName = $"{Guid.NewGuid()}{PictureUrl.FileName}";
                string filePath = Path.Combine(uploadsFolder, uniqueFileName);

                using (var fileStream = new FileStream(filePath, FileMode.Create))
                {
                    await PictureUrl.CopyToAsync(fileStream);
                }

            
            var LogoRepo = _unitOfWork.Repository<Logo>();
            var Logo = new Logo()
            {
                Name = Name,
                PictureUrl = "images/Logo/" + uniqueFileName,
                Cost = Cost,
                Quantity = Quantity
            };
            //Add Locally 
            await LogoRepo.AddAsync(Logo);

            var Result = await _unitOfWork.CompleteAsync();
            if (Result <= 0)
                return null;

            return Logo;



        } 
        #endregion

        #region Delete-Logo
        public async Task<bool> DeleteLogo(int Id)
        {

            // Retrieve the existing product from the repository
            var existingLogo = await _unitOfWork.Repository<Logo>().GetbyIdAsync(Id);

            // If the product doesn't exist, return false or throw an exception as per your requirements
            if (existingLogo == null)
            {
                return false;
            }

            // Remove the product from the repository
            _unitOfWork.Repository<Logo>().DeleteAsync(existingLogo);

            // Save changes
            var result = await _unitOfWork.CompleteAsync();

            // Return true if deletion was successful (result > 0), otherwise false
            return result > 0;
        }

        #endregion

        #region Update-Logo
        public async  Task<Logo?> UpdateLogo(int Id, string Name, IFormFile? PictureUrl, decimal Cost, int Quantity)
        {
            var existingLogo = await _unitOfWork.Repository<Logo>().GetbyIdAsync(Id);

            // If the product doesn't exist, return null or throw an exception as per your requirements
            if (existingLogo == null)
            {
                return null;
            }
            if(PictureUrl is not null)
            {
                string uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot\\images", "Logo");
                string uniqueFileName = $"{Guid.NewGuid()}{PictureUrl.FileName}";
                string filePath = Path.Combine(uploadsFolder, uniqueFileName);

                using (var fileStream = new FileStream(filePath, FileMode.Create))
                {
                    await PictureUrl.CopyToAsync(fileStream);
                }
                existingLogo.PictureUrl = "images/Logo/" + uniqueFileName;
            }
           
         
            else
            {
                var logo = await _unitOfWork.Repository<Logo>().GetbyIdAsync(Id);
                if(logo!=null)
                {
                    existingLogo.PictureUrl = logo?.PictureUrl;

                }
            }

            existingLogo.Name = Name;
            existingLogo.Cost = Cost;

            _unitOfWork.Repository<Logo>().UpdateAsync(existingLogo);

            // Save changes
            var result = await _unitOfWork.CompleteAsync();
            if (result <= 0)
            {
                return null;
            }

            return existingLogo;

        }
        #endregion
    }
   

}

