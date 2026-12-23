using Ai_Shop.Core.Entities;
using Ai_Shop.Core.Repositories.contract;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ai_Shop.Core
{
    public interface IUnitOfWork :IAsyncDisposable
    {
        public IProductRepository ProductsRepository { get; set; }
        IGenericRepository<TEntity> Repository<TEntity>() where TEntity : BaseEntity;

        Task<int> CompleteAsync();
    }
}
