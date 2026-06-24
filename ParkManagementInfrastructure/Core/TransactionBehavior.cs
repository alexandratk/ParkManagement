using MediatR;
using Microsoft.EntityFrameworkCore;
using ParkMagementApplication.Core;
using ParkManagement.Infrastructure.DataContext;

namespace ParkManagementInfrastructure.Core;

public sealed class TransactionBehavior<TRequest, TResponse>(ParkManagementDataContext dbContext)
: IPipelineBehavior<TRequest, TResponse>
where TRequest : ITransactionalRequest
{
    public async Task<TResponse> Handle(
        TRequest request,
        RequestHandlerDelegate<TResponse> next,
        CancellationToken cancellationToken)
    {
        if (request is not ITransactionalRequest transactionalRequest)
        {
            return await next();
        }

        await using var transaction =
            await dbContext.Database.BeginTransactionAsync(transactionalRequest.IsolationLevel, cancellationToken);

        try
        {
            var response = await next();

            await dbContext.SaveChangesAsync(cancellationToken);

            await transaction.CommitAsync(cancellationToken);

            return response;
        }
        catch
        {
            await transaction.RollbackAsync(cancellationToken);
            throw;
        }
    }
}