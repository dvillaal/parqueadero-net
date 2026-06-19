using Parqueadero.Domain.Entities;

namespace Parqueadero.API.DTOs.request;

public class RegistrarEntradaRequest
{
    public string Placa { get; set; } = string.Empty;
    public TipoVehiculo TipoVehiculo { get; set; }
}