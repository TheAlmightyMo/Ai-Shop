using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ai_Shop.Core.Entities
{
    public class CustomerBasket
    {
        public string Id { get; set; }
        public List<BasketItem> Items { get; set; }

        #region Payment Intent
        public string PaymentIntentId { get; set; }

        public string ClilentSecret { get; set; }

        public int? DeliveryMethodId { get; set; } // Optional

        public decimal ShippingCost { get; set; }
        #endregion

        public CustomerBasket(string id)
        {
            Id=id;
        }
    }
}
