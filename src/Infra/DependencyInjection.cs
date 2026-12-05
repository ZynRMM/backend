using Zyn.Infra.Database.Context;
using Zyn.Infra.Repository;
using Zyn.Infra.Service;

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Zyn.Infra;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddDbContext<DBContext>(options =>
            options.UseNpgsql(configuration.GetConnectionString("PostgreSQL"))
        );

        services.AddScoped<DeviceService>();
        services.AddScoped<DeviceRepository>();
        return services;
    }

}
