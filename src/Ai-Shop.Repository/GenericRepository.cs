using Ai_Shop.Core.Entities;
using Ai_Shop.Core.Repositories.contract;
using Ai_Shop.Core.Specifications;
using Ai_Shop.Repository.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ai_Shop.Repository
{
    public class GenericRepository<T> : IGenericRepository<T> where T : BaseEntity
    {
        public readonly StoreContext dbContext;

        public GenericRepository(StoreContext dbContext)
        {
            this.dbContext = dbContext;
        }

        #region Static Query
        public async Task<IReadOnlyList<T>> GetAllAsync()
        {

            return await dbContext.Set<T>().ToListAsync();
        }

        public async Task<T?> GetbyIdAsync(int id)
        {

            return await dbContext.Set<T>().FindAsync(id);
        }
        #endregion
        
        #region Dynamic Query
        async Task<IReadOnlyList<T>> IGenericRepository<T>.GetAllWithSpecAsync(ISpecification<T> spec)
        {
            return await ApllySpecifcation(spec).ToListAsync();
        }
        
        async Task<T?> IGenericRepository<T>.GetWithSpecAsync(ISpecification<T> spec)
        {
            return await ApllySpecifcation(spec).FirstOrDefaultAsync();
        }
      
        public async Task<int> GetCountWithSpecAsync(ISpecification<T> spec)
        {
            return await ApllySpecifcation(spec).CountAsync();
        }

        private IQueryable<T> ApllySpecifcation(ISpecification<T> spec)
        {
            return SpecifcationsEvaluator<T>.CreateQuery(dbContext.Set<T>(), spec);
        }


        #endregion

        #region Add-Query
        public async Task AddAsync(T entity)

       => await dbContext.Set<T>().AddAsync(entity);

        #endregion

        #region Update-Query
        public void UpdateAsync(T entity)
     => dbContext.Update(entity);

        #endregion

        #region Delete-Query
        public void DeleteAsync(T entity)
       => dbContext.Remove(entity); 
        #endregion

    }
}
