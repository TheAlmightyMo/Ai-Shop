using Ai_Shop.Core.Entities.Product_Aggregate;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ai_Shop.Core.Specifications
{
    public class UserSpecification :SpecificationBase<User>
    {
        public UserSpecification(string email):base(E =>E.Email == email)
        {
            Includes.Add(U => U.Include(UR => UR.Reviews));
        }
    }
}
