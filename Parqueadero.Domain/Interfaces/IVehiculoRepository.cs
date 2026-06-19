using Parqueadero.Domain.Entities;

namespace Parqueadero.Domain.Interfaces;

public interface IVehiculoRepository
{
    Task<Vehiculo?> BuscarPorPlaca(string placa);
    Task GuardarVehiculo(Vehiculo vehiculo);
}