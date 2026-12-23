using Ai_Shop.Core.Entities.Product_Aggregate;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ai_Shop.Core.Entities.Order_Aggregate
{
    public class ProductItemOrdered
    {
        public ProductItemOrdered()
        {
            
        }

        public ProductItemOrdered(int productId, string name, string size, string color)
        {
            ProductId = productId;
            Name = name;
          
            Size = size;
            Color = color;
        }

        public int ProductId { get; set; }
        public string Name { get; set; }
     
        public   string Size { get; set; }
        public   string Color { get; set; }
       
    }
}
