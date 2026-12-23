using Ai_Shop.Core.Entities.Product_Aggregate;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ai_Shop.Core.Entities.Order_Aggregate
{
    public class OrderItem :BaseEntity
    {
        public OrderItem()
        {
                
        }

        public OrderItem(ProductItemOrdered product, ICollection<Picture> pictureUrl, int quantity, decimal price)
        {
            Product = product;
            PictureUrl = pictureUrl;
            Quantity = quantity;
            Price = price;
        }

        public ProductItemOrdered Product { get; set; }
        public virtual ICollection<Picture> PictureUrl { get; set; } = new List<Picture>();
        public int Quantity { get; set; }
        public decimal Price { get; set; }

    }
}
