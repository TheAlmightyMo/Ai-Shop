using Ai_Shop.Core.Entities;
using Ai_Shop.Core.Entities.Product_Aggregate;
using Ai_Shop.Core.Specifications.Product_Specifications;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ai_Shop.Core.Services.contract
{
    public interface IProductService
    {
        Task<Product?> GetProductAsync(int productId);
        Task<int> GetCountAsync(ProductSpecParams specParams);
        Task<IReadOnlyList<Product>> GetProductsAsync(ProductSpecParams productSpecParams);
        public Task<Review?> CreateReviewAsync(string Email,int Rate,int ProductId,string? Comment);
        public Task<Product?> CreateProductAsync(string Name,string Description,decimal Price,bool isDesignable,int Quantity ,int TypeId, ICollection<IFormFile> pictures, ICollection<int> productColorsIds,ICollection<int> productSizesIds,ProductGenderType genderType,ProductStatus productStatus);
        public Task<Product?> UpdateProductAsync(int productId, string Name, string Description, decimal Price, bool isDesignable, int Quantity, int TypeId, ICollection<IFormFile> pictures, ICollection<int> productColorsIds, ICollection<int> productSizesIds, ProductGenderType genderType, ProductStatus productStatus);
        public Task<bool> DeleteProductAsync(int productId);
    }
}
