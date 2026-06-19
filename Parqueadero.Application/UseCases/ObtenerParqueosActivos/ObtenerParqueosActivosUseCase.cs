using Parqueadero.Domain.Entities;
using Parqueadero.Domain.Interfaces;

namespace Parqueadero.Application.UseCases.ObtenerParqueosActivos;

public class ObtenerParqueosActivosUseCase(
    IParqueoRepository parqueoRepository
)
{
    public async Task<IEnumerable<Parqueo>> ObtenerParqueosActivos(TipoVehiculo? tipoVehiculo)
    {
        return await parqueoRepository.ObtenerParqueosActivos(tipoVehiculo);
    }
}