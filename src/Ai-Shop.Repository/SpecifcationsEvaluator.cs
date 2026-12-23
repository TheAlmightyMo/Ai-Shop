using Ai_Shop.Core.Entities;
using Ai_Shop.Core.Specifications;
using Microsoft.EntityFrameworkCore;
using System;
using System.Buffers.Text;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ai_Shop.Repository
{
   
    internal static class SpecifcationsEvaluator <TEntity> where TEntity : BaseEntity
    {
        // Craete Query 
        // method for build query that take 2 parameters 1:dbset 2:object from class imlement interface Ispecification 
        public static IQueryable<TEntity> CreateQuery (IQueryable<TEntity> inputQuery , ISpecification<TEntity> spec) // dbSet
        {
            var query = inputQuery; // Any query start with dbset  //_dbContext.Set<T>()

            if (spec.Criteria is not null)
                query = query.Where(spec.Criteria); //p => p.id == Id


            if (spec.OrederBy is not null)
                query = query.OrderBy(spec.OrederBy);



            else if (spec.OrederByDescending is not null)
                query = query.OrderByDescending(spec.OrederByDescending);

            if (spec.IsPaginationEnabled) // IsPaginationEnabled => False set default value for skip and take
                query = query.Skip(spec.Skip).Take(spec.Take);

            //dbContext.Products.Where(p => p.id == Id).Include(p => p.ProductBrand).Include(p => p.ProductType).FirstOrDefaultAsync();
            query = spec.Includes.Aggregate(query, (currentQuery, IncludeExpression)
                => IncludeExpression(currentQuery));
                return query;

            
        }
            
    }
}
