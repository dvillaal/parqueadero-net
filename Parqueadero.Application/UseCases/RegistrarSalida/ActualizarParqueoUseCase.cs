using Parqueadero.Domain.Entities;
using Parqueadero.Domain.Interfaces;

namespace Parqueadero.Application.UseCases.RegistrarSalida;

public class ActualizarParqueoUseCase(
    IParqueoRepository parqueoRepository
)
{
    public async Task ActualizarParqueo(Parqueo parqueo)
    {
        await parqueoRepository.ActualizarParqueo(parqueo);
    }
}