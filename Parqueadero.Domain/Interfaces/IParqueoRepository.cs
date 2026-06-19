using Parqueadero.Domain.Entities;

namespace Parqueadero.Domain.Interfaces;

public interface IParqueoRepository
{
    Task<Parqueo?> BuscarActivoPorPlaca(string placa);
    Task GuardarParqueo(Parqueo parqueo);
    Task<int> ContarVehiculosPorTipo(TipoVehiculo tipoVehiculo);
    Task<IEnumerable<Parqueo>> ObtenerParqueosActivos(TipoVehiculo? tipoVehiculo = null);
    Task ActualizarParqueo(Parqueo parqueo);
}