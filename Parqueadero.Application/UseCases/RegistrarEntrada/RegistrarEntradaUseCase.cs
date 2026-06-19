using Parqueadero.Domain.Entities;

namespace Parqueadero.Application.UseCases.RegistrarEntrada;

public class RegistrarEntradaUseCase(
    VerificarVehiculoNoActivoUseCase verificarVehiculoNoActivoUseCase,
    ValidarPlacaUseCase validarPlacaUseCase,
    VerificarDisponibilidadUseCase verificarDisponibilidadUseCase,
    GuardarParqueoUseCase guardarParqueoUseCase
)
{
    public async Task RegistrarEntrada(String placa, TipoVehiculo tipoVehiculo)
    {
        await verificarVehiculoNoActivoUseCase.VerificarVehiculoNoActivo(placa);
        validarPlacaUseCase.ValidarPlaca(placa, tipoVehiculo);
        await verificarDisponibilidadUseCase.VerificarDisponibilidad(tipoVehiculo);
        await guardarParqueoUseCase.GuardarParqueo(placa, tipoVehiculo);
    }
}