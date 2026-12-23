using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Ai_Shop.Core.Entities.Product_Aggregate
{
    public class Color :BaseEntity
    {
        public string Name { get; set; }

        public virtual ICollection<ProductColor> ColorProducts { get; set; } = new HashSet<ProductColor>();//Navigational Property => MANY
    }
}
