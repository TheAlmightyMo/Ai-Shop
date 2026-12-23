using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ai_Shop.Core.Entities.Product_Aggregate
{
    public class ProductSize 

    {
        public int ProductId { get; set; } //ForeignKey => Product 
        public int SizeId { get; set; }//ForeignKey => Size  

        public virtual Product Product { get; set; } //Navigational Property =>ONE
        public virtual Size Size { get; set; }      //Navigational Property =>ONE

    }
}
