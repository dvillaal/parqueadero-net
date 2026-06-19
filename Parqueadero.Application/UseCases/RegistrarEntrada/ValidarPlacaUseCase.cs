using System.Text.RegularExpressions;
using Parqueadero.Domain.Entities;
using Parqueadero.Domain.Exceptions;

namespace Parqueadero.Application.UseCases.RegistrarEntrada;

public class ValidarPlacaUseCase
{
    public void ValidarPlaca(string placa, TipoVehiculo tipoVehiculo)
    {
        var patron = tipoVehiculo == TipoVehiculo.MOTO
            ? @"^[A-Za-z]{3}[0-9]{2}$"
            : @"^[A-Za-z]{3}[0-9]{3}$";
        
        if (!Regex.IsMatch(placa, patron))
            throw new PlacaInvalidaException(placa);
    }
}