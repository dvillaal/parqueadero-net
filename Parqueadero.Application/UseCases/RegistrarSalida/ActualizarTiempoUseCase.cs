using Parqueadero.Domain.Entities;

namespace Parqueadero.Application.UseCases.RegistrarSalida;

public class ActualizarTiempoUseCase
{
    public Parqueo ActualizarTiempo(Parqueo parqueo)
    {
        parqueo.HoraSalida = DateTime.Now;
        return parqueo;
    }
}