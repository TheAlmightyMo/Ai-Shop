using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ai_Shop.Core.Entities.Product_Aggregate
{
    public class ProductColor
    {
        public int ProductId { get; set; } //ForeignKey => Product
        public int ColorId { get; set; } //Foreign KEy =>Color 

        public virtual Product Product { get; set; } // Navigational Property => ONE
        public virtual Color Color { get; set; }   // Navigational Property => ONE
    }
}
