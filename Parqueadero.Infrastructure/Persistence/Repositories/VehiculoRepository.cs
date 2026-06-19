using Microsoft.EntityFrameworkCore;
using Parqueadero.Domain.Entities;
using Parqueadero.Domain.Interfaces;

namespace Parqueadero.Infrastructure.Persistence.Repositories;

public class VehiculoRepository(AppDbContext context) : IVehiculoRepository
{
    public async Task<Vehiculo?> BuscarPorPlaca(string placa)
    {
        return await context.Vehiculos
            .FirstOrDefaultAsync(v => v.Placa == placa);
    }

    public async Task GuardarVehiculo(Vehiculo vehiculo)
    {
        await context.Vehiculos.AddAsync(vehiculo);
        await context.SaveChangesAsync();
    }
}