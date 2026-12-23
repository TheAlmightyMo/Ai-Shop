using Ai_Shop.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ai_Shop.Core.Repositories.contract
{
    public interface IWishlistRepository
    {
        Task<CustomerWishlist?> GetWishlistAsync(string WishlistId);
        Task<CustomerWishlist?> UpdateWishlistAsync(CustomerWishlist Wishlist);
        Task<bool> DeleteWishlistAsync(string WishlistId);
        //Task<CustomerWishlist?> DeleteItemAsync(string wishlistId, int itemId);
        Task<(CustomerWishlist? wishlist, bool itemRemoved)> DeleteItemAsync(string wishlistId, int itemId);
    }
}
