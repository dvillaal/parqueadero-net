namespace Parqueadero.API.DTOs.response;

public class ParqueaderoConfigResponse
{
    public int CapacidadCarros { get; set; }
    public int CapacidadMotos { get; set; }
    public decimal TarifaHoraCarro { get; set; }
    public decimal TarifaHoraMoto { get; set; }
}