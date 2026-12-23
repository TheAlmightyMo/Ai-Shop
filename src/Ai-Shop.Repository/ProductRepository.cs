using Ai_Shop.Core.Entities;
using Ai_Shop.Core.Entities.Product_Aggregate;
using Ai_Shop.Core.Repositories.contract;
using Ai_Shop.Core.Specifications;
using Ai_Shop.Repository.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ai_Shop.Repository
{
    public class ProductRepository : GenericRepository<Product> , IProductRepository
    {
       

        public ProductRepository(StoreContext dbContext) : base(dbContext)
        {
           
        }

        public async Task<bool> IsProductInStock(int productId)
        {
            var product = await dbContext.Products.FirstOrDefaultAsync( p => p.Id == productId);
            if (product != null && product.Quantity > 0) 
                return true;
            else 
            return false; 

        }
        public async Task<ICollection<Picture>> GetProductPicturesAsync(int productId)
        {
            // Retrieve the product along with its pictures
            var product = await dbContext.Products
                .Include(p => p.ProdcutPictures)
                .FirstOrDefaultAsync(p => p.Id == productId);

            // If the product is found, return its pictures, otherwise return an empty list
            return product?.ProdcutPictures ?? new List<Picture>();
        }

    }
}
