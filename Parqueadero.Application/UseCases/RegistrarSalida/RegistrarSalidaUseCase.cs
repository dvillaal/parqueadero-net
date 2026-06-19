using Parqueadero.Domain.Entities;

namespace Parqueadero.Application.UseCases.RegistrarSalida;

public class RegistrarSalidaUseCase(
    VerificarVehiculoActivoUseCase verificarVehiculoActivoUseCase,
    ActualizarTiempoUseCase actualizarTiempoUseCase,
    CalcularTiempoUseCase calcularTiempoUseCase,
    CalcularCobroUseCase calcularCobroUseCase,
    ActualizarCobroUseCase actualizarCobroUseCase,
    ActualizarParqueoUseCase actualizarParqueoUseCase
)
{
    public async Task RegistrarSalida(string placa)
    {
        Parqueo parqueoActivo = await verificarVehiculoActivoUseCase.VerificarVehiculoActivo(placa);
        Parqueo parqueoConTiempo = actualizarTiempoUseCase.ActualizarTiempo(parqueoActivo);
        long horasEstacionamiento = calcularTiempoUseCase.CalcularTiempo(parqueoConTiempo);
        decimal cobro = calcularCobroUseCase.CalcularCobro(parqueoConTiempo, horasEstacionamiento);
        Parqueo parqueoConCobro = actualizarCobroUseCase.ActualizarCobro(parqueoConTiempo, cobro);
        await actualizarParqueoUseCase.ActualizarParqueo(parqueoConCobro);
    }
}