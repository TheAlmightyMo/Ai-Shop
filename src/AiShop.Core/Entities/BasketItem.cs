using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ai_Shop.Core.Entities
{
    public class BasketItem
    {
        public int Id { get; set; }
        public string productName { get; set; }
        public string PictureUrl { get; set; } 
        public string size { get; set;}
        public string color { get; set; }
        public decimal Price { get; set; }
        public int Quantity { get; set; }
    }
}
