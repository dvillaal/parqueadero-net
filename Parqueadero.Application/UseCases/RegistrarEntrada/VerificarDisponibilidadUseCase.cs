using Parqueadero.Domain.Entities;
using Parqueadero.Domain.Exceptions;
using Parqueadero.Domain.Interfaces;

namespace Parqueadero.Application.UseCases.RegistrarEntrada;

public class VerificarDisponibilidadUseCase(
    IParqueoRepository parqueoRepository,
    ParqueaderoConfig parqueaderoConfig
)
{
    public async Task VerificarDisponibilidad(TipoVehiculo tipoVehiculo)
    {
        int ocupados = await parqueoRepository.ContarVehiculosPorTipo(tipoVehiculo);

        int capacidadMaxima = tipoVehiculo == TipoVehiculo.CARRO
            ? parqueaderoConfig.CapacidadCarros
            : parqueaderoConfig.CapacidadMotos;

        if (ocupados >= capacidadMaxima)
            throw new ParqueaderoLlenoException(tipoVehiculo);

    }
    
}