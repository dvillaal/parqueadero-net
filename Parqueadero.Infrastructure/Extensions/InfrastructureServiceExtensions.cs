using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Parqueadero.Domain.Interfaces;
using Parqueadero.Infrastructure.Persistence;
using Parqueadero.Infrastructure.Persistence.Repositories;

namespace Parqueadero.Infrastructure.Extensions;

public static class InfrastructureServiceExtensions
{
    public static IServiceCollection AddInfrastructureServices(
        this IServiceCollection services, IConfiguration configuration)
    {
        // DbContext
        services.AddDbContext<AppDbContext>(options =>
            options.UseSqlServer(configuration.GetConnectionString("DefaultConnection")));

        // Repositorios
        services.AddScoped<IVehiculoRepository, VehiculoRepository>();
        services.AddScoped<IParqueoRepository, ParqueoRepository>();

        return services;
    }
}