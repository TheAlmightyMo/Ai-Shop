using Ai_Shop.Core.Entities.Order_Aggregate;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ai_Shop.Core.Specifications.Order_Specs
{
    public  class OrderSpecification :SpecificationBase<Order>
    {
        public OrderSpecification(string buyerEmail)
         : base(O => O.BuyerEmail == buyerEmail)
        {
            AddIncludes();

            AddOrederByDescending(O => O.OrderDate);
        }

        public OrderSpecification(int orderId, string buyerEmail)
            : base(O => O.Id == orderId && O.BuyerEmail == buyerEmail)
        {
            AddIncludes();
        }
        public OrderSpecification():base()
        {
            AddIncludes();
        }

        #region AddIncludesMethod
        private void AddIncludes()
        {
            Includes.Add(o => o.Include(d => d.DeliveryMethod));
            Includes.Add(o => o.Include(d => d.Items));
        }
        #endregion
    }
}
