using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ai_Shop.Core.Entities.Product_Aggregate
{
    public class Logo :BaseEntity
    {
        public string Name { get; set; }
        public DateTimeOffset DateofCreation { get; set; } = DateTimeOffset.UtcNow;
        public string PictureUrl { get; set; }

        public decimal Cost { get; set; }
        public int Quantity { get; set; }

        public virtual ICollection<ProductLogo> LogoProducts { get; set; } = new HashSet<ProductLogo>(); //navigatoinal Property => Many 

    }
}
