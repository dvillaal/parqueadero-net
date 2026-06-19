using Parqueadero.Domain.Entities;

namespace Parqueadero.Application.UseCases.RegistrarSalida;

public class CalcularTiempoUseCase
{
    public long CalcularTiempo(Parqueo parqueo)
    {
        var horaSalida = parqueo.HoraSalida
                         ?? throw new Exception("La hora de salida no ha sido registrada");

        var tiempo = horaSalida - parqueo.HoraIngreso;

        return (long)Math.Ceiling(tiempo.TotalHours);
    }
}