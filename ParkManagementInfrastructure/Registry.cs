using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using ParkMagement.Application.Core;
using ParkManagement.Infrastructure.Core;
using ParkManagement.Infrastructure.DataContext;
using ParkManagementInfrastructure.Core;

namespace ParkManagement.Infrastructure;

public static class Registry
{
    public static void RegisterServices(IConfiguration configuration, IServiceCollection serviceCollection)
    {
        serviceCollection.AddDbContext<ParkManagementDataContext>(options =>
            options.UseSqlServer(configuration.GetConnectionString("ParkManagement")));

        serviceCollection.AddMediatR(cfg =>
        {
            cfg.RegisterServicesFromAssembly(typeof(Registry).Assembly);
            cfg.AddOpenBehavior(typeof(TransactionBehavior<,>));
        });

        serviceCollection.AddTransient(
            typeof(IParkManagementRepository<>),
            typeof(ParkManagementRepository<>));
    }
}
