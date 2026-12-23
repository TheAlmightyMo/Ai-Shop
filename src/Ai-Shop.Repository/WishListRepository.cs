using Ai_Shop.Core.Entities;
using Ai_Shop.Core.Repositories.contract;
using StackExchange.Redis;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Ai_Shop.Repository
{
    public class WishlistRepository : IWishlistRepository
    {
        private readonly IDatabase _database;
        private readonly IWishlistRepository _wishlistRepository;

        public WishlistRepository(IConnectionMultiplexer redis)
        {
            _database = redis.GetDatabase();

        }
        public async Task<bool> DeleteWishlistAsync(string WishlistId)
        {
            return await _database.KeyDeleteAsync(WishlistId);
        }
        //public async Task<CustomerWishlist?> DeleteItemAsync(string wishlistId, int itemId)
        //{
        //    var wishlist = await GetWishlistAsync(wishlistId);

        //    if (wishlist == null)
        //    {
        //        return null;
        //    }

        //    var itemToRemove = wishlist.Items.FirstOrDefault(item => item.Id == itemId);

        //    if (itemToRemove != null)
        //    {
        //        wishlist.Items.Remove(itemToRemove);

        //        return await UpdateWishlistAsync(wishlist);
        //    }

        //    return wishlist;
        //}

        public async Task<(CustomerWishlist? wishlist, bool itemRemoved)> DeleteItemAsync(string wishlistId, int itemId)
        {
            var wishlist = await GetWishlistAsync(wishlistId);
            if (wishlist == null)
            {
                return (null, false);
            }

            var itemToRemove = wishlist.Items.FirstOrDefault(item => item.Id == itemId);
            if (itemToRemove != null)
            {
                wishlist.Items.Remove(itemToRemove);
                var updatedWishlist = await UpdateWishlistAsync(wishlist);
                return (updatedWishlist, true);
            }

            return (wishlist, false);
        }
        //public async Task<CustomerWishlist?> DeleteItemAsync(string wishlistId, int itemId)
        //{
        //    var wishlist = await GetWishlistAsync(wishlistId);

        //    if (wishlist == null)
        //    {
        //        return null;
        //    }

        //    var itemToRemove = wishlist.Items.FirstOrDefault(item => item.Id == itemId);

        //    if (itemToRemove == null)
        //    {
        //        throw new ArgumentException($"Wishlist item with ID {itemId} not found.");
        //    }

        //    wishlist.Items.Remove(itemToRemove);

        //    // Check if wishlist is empty after removal (important!)
        //    if (wishlist.Items.Count == 0)
        //    {
        //        // Handle the case where the only item was removed
        //        return null; // Or consider returning an empty wishlist object
        //    }

        //    return await UpdateWishlistAsync(wishlist);
        //}



        public async Task<CustomerWishlist?> GetWishlistAsync(string WishlistId)
        {
            var Wishlist = await _database.StringGetAsync(WishlistId);
            return Wishlist.IsNull ? null : JsonSerializer.Deserialize<CustomerWishlist>(Wishlist);
        }

        public async Task<CustomerWishlist?> UpdateWishlistAsync(CustomerWishlist Wishlist)
        {
            foreach (var item in Wishlist.Items)
            {
                item.IsFavourite = true;
            }
            var JsonWishlist = JsonSerializer.Serialize(Wishlist);
            var CreatedOrUpdated = await _database.StringSetAsync(Wishlist.Id, JsonWishlist, TimeSpan.FromDays(1));
            if (!CreatedOrUpdated) return null;
            return await GetWishlistAsync(Wishlist.Id);
        }
    }
}
