using Ai_Shop.Core.Entities;
using Ai_Shop.Core.Entities.Product_Aggregate;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ai_Shop.Core.Repositories.contract
{
    public interface IProductRepository :IGenericRepository <Product>
    {
        Task<bool> IsProductInStock(int productId);
        public Task<ICollection<Picture>> GetProductPicturesAsync(int productId);
    }
}
