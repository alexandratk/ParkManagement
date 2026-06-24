using MediatR;
using Microsoft.Extensions.Logging;
using ParkMagement.Application.DTOs.Common;

namespace ParkMagement.Application.Behaviors;

public sealed class CommonResponseExceptionBehavior<TRequest, TResponse>
: IPipelineBehavior<TRequest, TResponse>
where TRequest : notnull
where TResponse : ICommonResponse, new()
{
    private readonly ILogger<CommonResponseExceptionBehavior<TRequest, TResponse>> _logger;

    public CommonResponseExceptionBehavior(
        ILogger<CommonResponseExceptionBehavior<TRequest, TResponse>> logger)
    {
        _logger = logger;
    }

    public async Task<TResponse> Handle(
        TRequest request,
        RequestHandlerDelegate<TResponse> next,
        CancellationToken cancellationToken)
    {
        try
        {
            return await next(cancellationToken);
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "Exception while handling request {RequestName}",
                typeof(TRequest).Name);

            var response = new TResponse();

            response.Errors.Add(new ErrorDto
            {
                ErrorId = Guid.NewGuid().ToString(),
                ErrorMessage = ex.Message
            });

            return response;
        }
    }
}
