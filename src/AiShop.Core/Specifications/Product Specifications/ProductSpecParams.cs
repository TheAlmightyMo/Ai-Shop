using Ai_Shop.Core.Entities.Product_Aggregate;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ai_Shop.Core.Specifications.Product_Specifications
{
    public class ProductSpecParams
    {
        #region Pagination
        // Page Size
        private const int MaxPageSize = 10;
        private int pageSize = 5; //Default pageSize  if frontend not Customize

        public int PageSize
        {
            get { return pageSize; }
            set { pageSize = value > MaxPageSize ? MaxPageSize : value; }
        }
        // Page Index 
        public int PageIndex { get; set; } = 1; // Default start from page 1 
        #endregion

        #region Search
        // full Poroperty to always set Name.ToLower()
        private string? search;

        public string? Search
        {
            get { return search; }
            set { search = value?.ToLower(); }
        }

        #endregion

        public string? sort { get; set; }

        public ProductGenderType? gendertype { get; set; }

        public int? typeId { get; set; }

        public bool isDesigned { get; set; }

    }
}
