namespace Parqueadero.Domain.Entities;

public enum TipoVehiculo
{
    CARRO,
    MOTO
}

public class Vehiculo
{
    public string Placa { get; set; } = string.Empty;
    public TipoVehiculo TipoVehiculo { get; set; }
}