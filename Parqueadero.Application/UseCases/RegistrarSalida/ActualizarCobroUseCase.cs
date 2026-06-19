using Parqueadero.Domain.Entities;

namespace Parqueadero.Application.UseCases.RegistrarSalida;

public class ActualizarCobroUseCase
{
    public Parqueo ActualizarCobro(Parqueo parqueo, decimal cobro)
    {
        parqueo.ValorCobrado = cobro;
        return parqueo;
    }
}