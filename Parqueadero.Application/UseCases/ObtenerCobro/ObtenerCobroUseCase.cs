using Parqueadero.Application.UseCases.RegistrarSalida;
using Parqueadero.Domain.Entities;
using Parqueadero.Domain.Interfaces;

namespace Parqueadero.Application.UseCases.ObtenerCobro;

public class ObtenerCobroUseCase(
    VerificarVehiculoActivoUseCase verificarVehiculoActivoUseCase,
    CalcularTiempoUseCase calcularTiempoUseCase,
    CalcularCobroUseCase calcularCobroUseCase
)
{
    public async Task<decimal> ObtenerCobro(string placa)
    {
        Parqueo parqueoActivo = await verificarVehiculoActivoUseCase.VerificarVehiculoActivo(placa);
        long horasEstacionamiento = calcularTiempoUseCase.CalcularTiempo(parqueoActivo);
        return calcularCobroUseCase.CalcularCobro(parqueoActivo, horasEstacionamiento);
    }
}