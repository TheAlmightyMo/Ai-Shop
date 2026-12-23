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
    public class BasketRepository : IBasketRepository
    {
        private readonly IDatabase _database;

        public BasketRepository(IConnectionMultiplexer redis)
        {
            _database = redis.GetDatabase();
        }
        public async Task<bool> DeleteBasketAsync(string BasketId)
        {
            return await _database.KeyDeleteAsync(BasketId);
        }
        //public async Task<bool> DeleteItemAsync(string BasketId, int itemId)
        //{
        //    var basket = await GetBasketAsync(BasketId);
        //    if (basket == null)
        //    {
        //        return false;
        //    }

        //    var itemToRemove = basket.Items.FirstOrDefault(item => item.Id == itemId);
        //    if (itemToRemove == null)
        //    {
        //        return false;
        //    }

        //    basket.Items.Remove(itemToRemove);
        //    await UpdateBasketAsync(basket);

        //    return true; 
        //}
        public async Task<bool> DeleteItemAsync(string BasketId, int itemId)
        {
            var basket = await GetBasketAsync(BasketId);
            if (basket == null)
            {
                return false;
            }

            var itemToRemove = basket.Items.FirstOrDefault(item => item.Id == itemId);
            if (itemToRemove == null)
            {
                return false;
            }

            basket.Items.Remove(itemToRemove);
            await UpdateBasketAsync(basket);

            return true;
        }

        public async Task<CustomerBasket?> GetBasketAsync(string BasketId)
        {
            var Basket = await _database.StringGetAsync(BasketId);
            return Basket.IsNull ? null : JsonSerializer.Deserialize<CustomerBasket>(Basket);
        }

        public async Task<CustomerBasket?> UpdateBasketAsync(CustomerBasket Basket)
        {
            var JsonBasket = JsonSerializer.Serialize(Basket);
            var CreatedOrUpdated = await _database.StringSetAsync(Basket.Id, JsonBasket, TimeSpan.FromDays(1));
            if (!CreatedOrUpdated) return null;
            return await GetBasketAsync(Basket.Id);
        }
    }
}
