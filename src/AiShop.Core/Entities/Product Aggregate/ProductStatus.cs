using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Ai_Shop.Core.Entities.Product_Aggregate
{
    public enum ProductStatus
    {
        [EnumMember (Value ="In Stock")]
        InStock ,


        [EnumMember (Value ="Out Of Stock")]
        OutOfStock,

    }
}
