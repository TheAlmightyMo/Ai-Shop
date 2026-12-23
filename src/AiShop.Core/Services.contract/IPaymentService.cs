using Ai_Shop.Core.Entities;
using Ai_Shop.Core.Entities.Order_Aggregate;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ai_Shop.Core.Services.contract
{
    public interface IPaymentService
    {
        // Strong Customer Auth
        //Create (Payment Intent ) => Options like amount
        // return type of CustomerBasket by basketId
        Task<CustomerBasket?> CreateOrUpdatePaymentIntent(string basketId);
        Task<Order> UpdatePaymentIntentToSucceedOrFaild(string paymentIntentId , bool isSucceeded);

    }
}
