namespace Parqueadero.Domain.Entities;

public class Parqueo
{
    public int Id { get; set; }
    public Vehiculo Vehiculo { get; set; } = null!;
    public DateTime HoraIngreso { get; set; }
    public DateTime? HoraSalida { get; set; }
    public decimal? ValorCobrado { get; set; }
}