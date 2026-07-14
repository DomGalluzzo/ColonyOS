using ColonyOS.Shared.Repositories;
using Microsoft.EntityFrameworkCore;

namespace ColonyOS.Shared.UnitOfWork
{
    public interface IUnitOfWork<TContext> : IDisposable where TContext : DbContext
    {
        IRepository<TEntity> Repository<TEntity>() where TEntity : class;
        Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
    }
}
