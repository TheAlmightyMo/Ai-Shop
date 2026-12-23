using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ai_Shop.Core.Entities.Order_Aggregate
{
    public class Order:BaseEntity
    {
        public Order()
        {
                
        }
        public Order(string buyerEmail, Address shippingAddress, DeliveryMethod deliveryMethod, ICollection<OrderItem> items, decimal subtotal, string paymentIntentId)
        {
            BuyerEmail = buyerEmail;
            ShippingAddress = shippingAddress;
            DeliveryMethod = deliveryMethod;
            Items = items;
            Subtotal = subtotal;
            PaymentIntentId = paymentIntentId;
        }

        public string BuyerEmail { get; set; }
        public DateTimeOffset OrderDate { get; set; } = DateTimeOffset.UtcNow;
        public OrderStatus Status { get; set; } = OrderStatus.Pending;
        public Address ShippingAddress { get; set; } //not a navigational property => beacuse address will mapped in the same table of order 

        //public int DeliveryMethodId { get; set; } //Foreign key 
        public virtual DeliveryMethod DeliveryMethod { get; set; } //navigational property =>ONE =>Acutally will delivered by one Method

        public virtual ICollection<OrderItem> Items { get; set; } = new HashSet<OrderItem>(); //navigational property =>many

        public decimal Subtotal { get; set; } //Sumission of ProductPrice *quantity 

        public decimal GetTotal()
            => Subtotal + DeliveryMethod.Cost;
        public string PaymentIntentId { get; set; } 

    }
}
