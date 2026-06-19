namespace Parqueadero.Domain.Exceptions;

public class PlacaInvalidaException : DomainException
{
    public PlacaInvalidaException(string placa)
        : base($"La placa {placa} no es válida")
    {}
}