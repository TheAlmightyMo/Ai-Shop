using Ai_Shop.Core.Entities;
using Microsoft.EntityFrameworkCore.Query;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Ai_Shop.Core.Specifications
{
    public interface ISpecification<T> where T : BaseEntity
    {
        public Expression<Func<T,bool>> Criteria { get; set; } // Where => //varriable that conatin value that i will be  sent to where 
        //public List<Expression<Func<T,object>>> Includes { get; set; } //Includes
        List<Func<IQueryable<T>, IIncludableQueryable<T, object>>> Includes { get; }

        public Expression<Func<T, object>> OrederBy { get; set; }
        public Expression<Func<T, object>> OrederByDescending { get; set; }

        public int Take { get; set; }
        public int Skip { get; set; }
        public bool IsPaginationEnabled { get; set; }
    }
}
