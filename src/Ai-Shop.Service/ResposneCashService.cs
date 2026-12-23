using Ai_Shop.Core.Services.contract;
using StackExchange.Redis;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Ai_Shop.Service
{
    public class ResposneCashService : IResponseCashService
    {
        private readonly IDatabase _database;
        public ResposneCashService(IConnectionMultiplexer redis)
        {
            _database= redis.GetDatabase();
        }
        public async Task CashResponseAsync(string cashKey, object response, TimeSpan timeToLive)
        {
            if (response is null) return;

            var SerializedOptions = new JsonSerializerOptions() { PropertyNamingPolicy = JsonNamingPolicy.CamelCase };

            var SerialazedResponse = JsonSerializer.Serialize(response , SerializedOptions);

            await _database.StringSetAsync(cashKey, SerialazedResponse, timeToLive);
        }

        public async Task<string?> GetCashedResponseAsync(string cashKey)
        {
           var CashedResponse = await _database.StringGetAsync(cashKey);

            if (CashedResponse.IsNullOrEmpty) return null;

            return CashedResponse;

        }
    }
}
