namespace Parqueadero.Domain.Exceptions;

public class VehiculoEnParqueaderoException : DomainException
{
    public VehiculoEnParqueaderoException(string placa)
        : base($"El vehículo con placa {placa} ya se encuentra en el parqueadero")
    {}
}