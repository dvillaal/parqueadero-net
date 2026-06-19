using Parqueadero.Domain.Entities;
using Parqueadero.Domain.Exceptions;
using Parqueadero.Domain.Interfaces;

namespace Parqueadero.Application.UseCases.RegistrarSalida;

public class VerificarVehiculoActivoUseCase(
    IParqueoRepository parqueoRepository
)
{
    public async Task<Parqueo> VerificarVehiculoActivo(string placa)
    {
        var parqueo = await parqueoRepository.BuscarActivoPorPlaca(placa);

        if (parqueo is null)
            throw new ParqueoNoEncontradoException(placa);

        return parqueo;
    }
}