using Parqueadero.Application.UseCases.ObtenerCobro;
using Parqueadero.Application.UseCases.ObtenerParqueosActivos;
using Parqueadero.Application.UseCases.RegistrarEntrada;
using Parqueadero.Application.UseCases.RegistrarSalida;
using Parqueadero.Domain.Entities;

namespace Parqueadero.API.Handlers;

public class ParqueaderoHandler (
    RegistrarEntradaUseCase registrarEntradaUseCase,
    RegistrarSalidaUseCase registrarSalidaUseCase,
    ObtenerParqueosActivosUseCase obtenerParqueosActivosUseCase,
    ObtenerCobroUseCase obtenerCobroUseCase
)
{
    public async Task RegistrarEntrada(string placa, TipoVehiculo tipoVehiculo)
    {
        await registrarEntradaUseCase.RegistrarEntrada(placa, tipoVehiculo);
    }

    public async Task RegistrarSalida(string placa)
    {
        await registrarSalidaUseCase.RegistrarSalida(placa);
    }
    
    public async Task<IEnumerable<Parqueo>> ObtenerParqueosActivos(TipoVehiculo? tipoVehiculo)
    {
        return await obtenerParqueosActivosUseCase.ObtenerParqueosActivos(tipoVehiculo);
    }
    
    public async Task<decimal> ObtenerCobro(string placa)
    {
        return await obtenerCobroUseCase.ObtenerCobro(placa);
    }
}