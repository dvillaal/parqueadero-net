namespace Parqueadero.Domain.Exceptions;

public class ParqueoNoEncontradoException : DomainException
{
    public ParqueoNoEncontradoException(string placa)
        : base($"El vehículo {placa} no se encuentra en el parqueadero")
    {}
}