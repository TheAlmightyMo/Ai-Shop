using Ai_Shop.Core.Entities;
using Ai_Shop.Core.Entities.Product_Aggregate;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ai_Shop.Core.Specifications.Product_Specifications
{
    public class ProductSpecifications : SpecificationBase<Product>
    {
        //This constructor will be used to get All products as critriea ==null 
        public ProductSpecifications(ProductSpecParams specParams)
            //   if null or empty  
        :base(P =>(string.IsNullOrEmpty(specParams.Search) || P.Name.ToLower().Contains(specParams.Search))&&
         (!specParams.gendertype.HasValue ||P.GenderType == specParams.gendertype) && 
         (!specParams.typeId.HasValue     || P.TypeId == specParams.typeId) &&
         (P.IsDesignable == specParams.isDesigned)

         )
        {
            AddIncludes();

            AddSorting(specParams.sort);

            ApplyPagination(specParams.PageSize * (specParams.PageIndex - 1), specParams.PageSize);

        }

        //this constructor will be used for creating  an object,that will be used to get product with id
        public ProductSpecifications(int id) :base(P=> P.Id ==id)
        {
            AddIncludes();
         
        }
        #region constructorForDesignedProduct

        //This Constructor will be used for creating  an object,that will be used to GetDesignedproduct and sorting it by name deafult 
        public ProductSpecifications(string sort, bool isDesigned) : base(P => P.IsDesignable == true)
        {
            AddIncludes();

            AddSorting(sort);

        }
        #endregion

        private void AddIncludes()
        {
            Includes.Add(p => p.Include(pc => pc.ProductColors)/*.ThenInclude(ps => ps.Color)*/);
            Includes.Add(p => p.Include(ps => ps.ProductSizes)/*.ThenInclude(ps => ps.Size)*/);
            Includes.Add(p => p.Include(pp => pp.ProdcutPictures)) ;
            //Includes.Add(p => p.Include(PR => PR.Reviews)) ;  //Enabled lazy loading mode for getting this
            //Includes.Add(p => p.Include(ps => ps.Reviews).ThenInclude(ps => ps.Comments)); //Enabled lazy loading mode for getting this
            Includes.Add(p => p.Include(p=>p.Type));
          
        }

        private void AddSorting(string sort)
        {
            if (!string.IsNullOrEmpty(sort))
            {
                switch (sort)
                {
                    case "priceAsc":
                        AddOrederBy(P => P.Price);
                        break;
                    case "priceDesc":
                        AddOrederByDescending(P => P.Price);
                        break;
                    case "DateOfCreation":
                        AddOrederByDescending( p => p.DateofCreation ??DateTimeOffset.MinValue) ;
                        break;
                    default:
                        AddOrederBy(P => P.Name);
                        break;
                }
            }
            else
                AddOrederBy(P => P.Name);
        }
    }
}
