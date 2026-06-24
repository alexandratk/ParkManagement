using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using ParkMagement.Application.Behaviors;
using ParkMagementApplication.Services;

namespace ParkMagement.Application;

public static class Registry
{
    public static void RegisterServices(IConfiguration configuration, IServiceCollection serviceCollection)
    {
        serviceCollection.AddTransient<IDateTimeProvider, DateTimeProvider>();

        serviceCollection.AddMediatR(cfg =>
        {
            cfg.RegisterServicesFromAssembly(typeof(Registry).Assembly);

            cfg.AddOpenBehavior(typeof(CommonResponseExceptionBehavior<,>));
        });
    }
}
