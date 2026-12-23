using Ai_Shop.Core.Entities.Order_Aggregate;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ai_Shop.Core.Services.contract
{
    public interface IOrderService

    {
        public Task<Order?> CreateOrderAsync(string buyerEmail, string basketId, int deliveryMethodId, Address shippingAddress);
        public Task<IReadOnlyList<Order>> GetOrdersForUserAsync(string buyerEmail);

        public Task<Order?> GetOrderByIdForUserAsync(string buyerEmail, int orderId);

        public  Task<IReadOnlyList<DeliveryMethod>> GetDeliveryMethodsAsync();
        public Task<IReadOnlyList<Order>> GetOrders();
        public Task<Order?> EditOrderAsync(int orderId, string buyerEmail, string basketId, int deliveryMethodId, Address shippingAddress);
        public  Task<bool> DeleteOrderAsync(int orderId);
    }
}
