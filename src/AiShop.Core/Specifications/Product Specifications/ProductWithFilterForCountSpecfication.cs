using Ai_Shop.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ai_Shop.Core.Specifications.Product_Specifications
{
    public class ProductWithFilterForCountSpecfication : SpecificationBase<Product>
    {
        public ProductWithFilterForCountSpecfication(ProductSpecParams specParams)
            :base(P => (string.IsNullOrEmpty(specParams.Search) || P.Name.ToLower().Contains(specParams.Search))&&
                 ( P.IsDesignable == specParams.isDesigned) &&
                 ( !specParams.gendertype.HasValue || P.GenderType == specParams.gendertype) &&
                 (!specParams.typeId.HasValue || P.TypeId == specParams.typeId))

        {
        //    (!specParams.gendertype.HasValue || P.GenderType == specParams.gendertype) &&
        //(!specParams.typeId.HasValue || P.TypeId == specParams.typeId)
        }
    }
}
