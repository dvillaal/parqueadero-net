using Parqueadero.Domain.Entities;

namespace Parqueadero.Domain.Exceptions;

public class ParqueaderoLlenoException : DomainException
{
    public ParqueaderoLlenoException(TipoVehiculo tipoVehiculo)
        : base($"El parqueadero no tiene disponibilidad para {tipoVehiculo}")
    {}
}