using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ai_Shop.Core.Entities.Product_Aggregate
{
    public class ProductLogo
    {
        //Foreign Key =>ProductId
        public int ProductId { get; set; }

        //Foreign Key =>LogoId
        public int LogoId { get; set; }

        //Navigational Property => ONE
        public virtual Product Product { get; set; }
        public virtual Logo Logo  { get; set; }
    }
}
