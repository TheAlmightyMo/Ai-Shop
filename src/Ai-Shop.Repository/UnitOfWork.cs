using Ai_Shop.Core;
using Ai_Shop.Core.Entities;
using Ai_Shop.Core.Repositories.contract;
using Ai_Shop.Repository.Data;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ai_Shop.Repository
{
    public class UnitOfWork : IUnitOfWork
    {
        #region Properties
        private readonly StoreContext _dbContext;
        private Hashtable _repositories;
        public IProductRepository ProductsRepository { get; set; } //beacuse Product Entity  has her own Repo that inherit from Generic Repo

        #endregion

        #region constructor
        public UnitOfWork(StoreContext dbContext)
        {
            _dbContext = dbContext;
            _repositories = new Hashtable();
            ProductsRepository = new ProductRepository(_dbContext); //intailize Product Repo and Inject dbContext object
        }
        #endregion

        #region Methods
        #region Complete-async
        //simulate complete in dbContext
        public async Task<int> CompleteAsync()
        => await _dbContext.SaveChangesAsync();

        #endregion

        #region Dispose-async 
        //simulate Dispose in dbContext
        public ValueTask DisposeAsync()
       => _dbContext.DisposeAsync();

        #endregion

        #region Method-to-return-Repository

        public IGenericRepository<TEntity> Repository<TEntity>() where TEntity : BaseEntity
        {
            var Key = typeof(TEntity).Name;
            if (!_repositories.ContainsKey(Key))
            {
                var repository = new GenericRepository<TEntity>(_dbContext);
                _repositories.Add(Key, repository);
            }
            return _repositories[Key] as IGenericRepository<TEntity>;
        }
        #endregion 
        #endregion

    }
}
