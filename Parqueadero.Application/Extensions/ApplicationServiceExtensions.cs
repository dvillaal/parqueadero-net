using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Parqueadero.Application.UseCases;
using Parqueadero.Application.UseCases.ObtenerCobro;
using Parqueadero.Application.UseCases.ObtenerParqueosActivos;
using Parqueadero.Application.UseCases.RegistrarEntrada;
using Parqueadero.Application.UseCases.RegistrarSalida;

namespace Parqueadero.Application.Extensions;

public static class ApplicationServiceExtensions
{
    public static IServiceCollection AddApplicationServices(
        this IServiceCollection services, IConfiguration configuration)
    {
        // Configuración del parqueadero
        var config = configuration
            .GetSection("ParqueaderoConfig")
            .Get<ParqueaderoConfig>()!;
            
        services.AddSingleton(config);

        // Casos de uso - RegistrarEntrada
        services.AddScoped<ValidarPlacaUseCase>();
        services.AddScoped<VerificarVehiculoNoActivoUseCase>();
        services.AddScoped<VerificarDisponibilidadUseCase>();
        services.AddScoped<GuardarParqueoUseCase>();
        services.AddScoped<RegistrarEntradaUseCase>();
        
        // Casos de uso - RegistrarSalida
        services.AddScoped<ActualizarCobroUseCase>();
        services.AddScoped<ActualizarParqueoUseCase>();
        services.AddScoped<ActualizarTiempoUseCase>();
        services.AddScoped<CalcularCobroUseCase>();
        services.AddScoped<CalcularTiempoUseCase>();
        services.AddScoped<RegistrarSalidaUseCase>();
        services.AddScoped<VerificarVehiculoActivoUseCase>();
        
        // Casos de uso - ObtenerParqueosActivos
        services.AddScoped<ObtenerParqueosActivosUseCase>();
        
        // Casos de uso - ObtenerCobroUseCase
        services.AddScoped<ObtenerCobroUseCase>();

        return services;
    }
}