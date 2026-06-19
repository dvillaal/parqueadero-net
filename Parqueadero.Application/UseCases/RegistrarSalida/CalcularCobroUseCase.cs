using Parqueadero.Domain.Entities;

namespace Parqueadero.Application.UseCases.RegistrarSalida;

public class CalcularCobroUseCase(
    ParqueaderoConfig parqueaderoConfig
)
{
    public decimal CalcularCobro(Parqueo parqueo, long horasEstacionamiento)
    {
        var tarifa = parqueo.Vehiculo.TipoVehiculo == TipoVehiculo.CARRO
            ? parqueaderoConfig.TarifaCarro
            : parqueaderoConfig.TarifaMoto;

        return tarifa * horasEstacionamiento;
    }
}