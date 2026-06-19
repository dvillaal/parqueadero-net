using Parqueadero.Domain.Entities;
using Parqueadero.Domain.Interfaces;

namespace Parqueadero.Application.UseCases.RegistrarEntrada;

public class GuardarParqueoUseCase(
    IVehiculoRepository vehiculoRepository,
    IParqueoRepository parqueoRepository
)
{
    public async Task GuardarParqueo(string placa, TipoVehiculo tipoVehiculo)
    {
        var vehiculo = await vehiculoRepository.BuscarPorPlaca(placa);

        if (vehiculo == null)
        {
            vehiculo = new Vehiculo { Placa = placa, TipoVehiculo = tipoVehiculo };
            await vehiculoRepository.GuardarVehiculo(vehiculo);
        }
        
        var parqueo = new Parqueo { Vehiculo = vehiculo, HoraIngreso =  DateTime.Now};
        
        await parqueoRepository.GuardarParqueo(parqueo);
    }
}