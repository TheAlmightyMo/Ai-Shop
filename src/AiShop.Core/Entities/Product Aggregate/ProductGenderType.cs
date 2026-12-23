using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Ai_Shop.Core.Entities.Product_Aggregate
{
    public enum ProductGenderType
    {
        //EnumMember : enum using the DataContractSerializer or similar serialization techniques
        //, the string representation of the enum members will be determined by the values provided in the EnumMember attribute.
        
        Female,

        Male,
 
        UniSex
    }
}
