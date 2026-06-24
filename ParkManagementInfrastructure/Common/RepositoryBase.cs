using Microsoft.EntityFrameworkCore;
using ParkManagement.Domain.Core;

namespace ParkManagement.Infrastructure.Common
{
    public abstract class RepositoryBase<T> where T : class, IBaseEntity, new()
    {
        private readonly DbSet<T>? dbSet;
        private readonly Exception? dbSetException;

        protected RepositoryBase(DbContext dbContext)
        {
            try
            {
                dbSet = dbContext.Set<T>();
            }
            catch (Exception ex)
            {
                dbSetException = ex;
            }
        }

        public IQueryable<T> AsQueryable()
        {
            ThrowIfInvalidDbSet();

            return this.dbSet!.AsQueryable();
        }

        public async Task<T> Create(Action<T> entityConfig, CancellationToken cancellationToken = default)
        {
            ThrowIfInvalidDbSet();

            var entry = new T()
            {
                Id = Guid.NewGuid()
            };

            entityConfig(entry);

            await dbSet!.AddAsync(entry, cancellationToken);

            return entry;
        }

        public void Update(T entity)
        {
            ThrowIfInvalidDbSet();

            this.dbSet!.Update(entity);
        }

        private void ThrowIfInvalidDbSet()
        {
            if (this.dbSetException is not null)
            {
                throw new AggregateException(
                    message: $"Can not create DbSet for {typeof(T)} due to: {this.dbSetException.Message}",
                    this.dbSetException);
            }
        }
    }
}
