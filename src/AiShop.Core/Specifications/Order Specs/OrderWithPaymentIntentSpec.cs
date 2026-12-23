using Ai_Shop.Core.Entities.Order_Aggregate;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ai_Shop.Core.Specifications.Order_Specs
{
    public class OrderWithPaymentIntentSpec :SpecificationBase<Order>
    {

        public OrderWithPaymentIntentSpec(string paymentIntentId)
           : base(order => order.PaymentIntentId == paymentIntentId)
        {

        }
    }
}
