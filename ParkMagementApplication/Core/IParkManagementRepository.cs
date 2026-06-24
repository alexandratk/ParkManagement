using ParkManagement.Domain.Core;

namespace ParkMagement.Application.Core;

public interface IParkManagementRepository<T> where T : IBaseEntity
{
    IQueryable<T> AsQueryable();

    Task<T> Create(Action<T> entityConfig, CancellationToken cancellationToken = default);

    void Update(T entity);
}
