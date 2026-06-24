namespace ParkManagementApi;

using Microsoft.EntityFrameworkCore;
using ParkManagement.Infrastructure.DataContext;
using ApplicationRegistry = ParkMagement.Application.Registry;
using InfrastructureRegistry = ParkManagement.Infrastructure.Registry;

public class Program
{
    public static async Task Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        builder.Services.AddControllers();

        ApplicationRegistry.RegisterServices(builder.Configuration, builder.Services);
        InfrastructureRegistry.RegisterServices(builder.Configuration, builder.Services);

        var app = builder.Build();

        using (var scope = app.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<ParkManagementDataContext>();
            await db.Database.MigrateAsync();
        }

        app.MapControllers();

        await app.RunAsync();
    }
}
