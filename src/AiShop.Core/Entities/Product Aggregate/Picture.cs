using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ai_Shop.Core.Entities.Product_Aggregate
{
    public class Picture :BaseEntity
    {
        public string PictureURL { get; set; }

        //Foreign Key => Product
        public int ProductId { get; set; } 
 
        //public virtual Product ProductPicture { get; set; } //Navigational Property => ONE
    }
}
