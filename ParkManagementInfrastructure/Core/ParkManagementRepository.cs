using ParkMagement.Application.Core;
using ParkManagement.Domain.Core;
using ParkManagement.Infrastructure.Common;
using ParkManagement.Infrastructure.DataContext;

namespace ParkManagement.Infrastructure.Core;

public class ParkManagementRepository<T> : RepositoryBase<T>, IParkManagementRepository<T>
    where T : class, IBaseEntity, new()
{
    public ParkManagementRepository(ParkManagementDataContext dbContext) : base(dbContext)
    {
    }
}
