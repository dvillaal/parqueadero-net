using Parqueadero.Domain.Exceptions;
using Parqueadero.Domain.Interfaces;

namespace Parqueadero.Application.UseCases.RegistrarEntrada;

public class VerificarVehiculoNoActivoUseCase(
    IParqueoRepository parqueoRepository
)
{
    public async Task VerificarVehiculoNoActivo(string placa)
    {
        var parqueoActivo = await parqueoRepository.BuscarActivoPorPlaca(placa);
        
        if (parqueoActivo != null)
        {
            throw new VehiculoEnParqueaderoException(placa);
        }
    }
}