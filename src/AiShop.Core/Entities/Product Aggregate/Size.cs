using Ai_Shop.Core.Entities.Product_Aggregate;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Ai_Shop.Core.Entities
{
    public class Size:BaseEntity
    {
        public string Name { get; set; }
        public virtual ICollection<ProductSize> SizeProducts { get; set; } = new HashSet<ProductSize>(); //Navigational Property => MANY
    }
}
