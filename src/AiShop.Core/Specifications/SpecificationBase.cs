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
    public class SpecificationBase<T> : ISpecification<T> where T : BaseEntity
    {
        public Expression<Func<T, bool>> Criteria { get; set; } = null; 
        //public List<Expression<Func<T, object>>> Includes { get; set; } = new List<Expression<Func<T, object>>>();
       
        public Expression<Func<T, object>> OrederBy { get; set; }
        public Expression<Func<T, object>> OrederByDescending { get; set; }

        public List<Func<IQueryable<T>, IIncludableQueryable<T, object>>> Includes { get; } =new List<Func<IQueryable<T>, IIncludableQueryable<T, object>>>();

        public int Take { get ; set ; }
        public int Skip { get; set; }
        public bool IsPaginationEnabled { get; set; }

        public SpecificationBase()
        {
            //Criteria => Null 
            //get all 
        }

        public SpecificationBase(Expression<Func<T,bool>> criteriaExpression)
        {
            
            Criteria = criteriaExpression;
            //Crateria => have Expression
            //for specific Product 
        }

        public void AddOrederBy(Expression<Func<T, object>> orederBy)
        {
            OrederBy = orederBy;
        }

        public void AddOrederByDescending(Expression<Func<T, object>> orederByDescending)
        {
            OrederByDescending = orederByDescending;
        }

        public void ApplyPagination(int skip, int take)
        {
            IsPaginationEnabled = true;
            Skip = skip;
            Take = take;
        }
    }
}
