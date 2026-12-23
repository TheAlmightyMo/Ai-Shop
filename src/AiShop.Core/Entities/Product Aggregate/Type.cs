using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ai_Shop.Core.Entities.Product_Aggregate
{
    public class Type :BaseEntity
    {
        public string Name { get; set; }
        public virtual ICollection<Product> ProductsType { get; set; } = new HashSet<Product>();
    }
}
