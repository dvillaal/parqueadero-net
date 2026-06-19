using Microsoft.EntityFrameworkCore;
using Parqueadero.Domain.Entities;
using Parqueadero.Domain.Interfaces;

namespace Parqueadero.Infrastructure.Persistence.Repositories;

public class ParqueoRepository(AppDbContext context) : IParqueoRepository
{
    public async Task<Parqueo?> BuscarActivoPorPlaca(string placa)
    {
        return await context.Parqueos
            .Include(p => p.Vehiculo)
            .FirstOrDefaultAsync(p => p.Vehiculo.Placa == placa
                                          && p.HoraSalida == null);
    }

    public async Task<IEnumerable<Parqueo>> ObtenerParqueosActivos(TipoVehiculo? tipoVehiculo = null)
    {
        var query = context.Parqueos
            .Include(p => p.Vehiculo)
            .Where(p => p.HoraSalida == null);

        if (tipoVehiculo.HasValue)
            query = query.Where(p => p.Vehiculo.TipoVehiculo == tipoVehiculo.Value);

        return await query.ToListAsync();
    }

    public async Task<int> ContarVehiculosPorTipo(TipoVehiculo tipoVehiculo)
    {
        return await context.Parqueos
            .Include(p => p.Vehiculo)
            .CountAsync(p => p.Vehiculo.TipoVehiculo == tipoVehiculo
                                 && p.HoraSalida == null);
    }

    public async Task GuardarParqueo(Parqueo parqueo)
    {
        await context.Parqueos.AddAsync(parqueo);
        await context.SaveChangesAsync();
    }
    
    public async Task ActualizarParqueo(Parqueo parqueo)
    {
        context.Parqueos.Update(parqueo);
        await context.SaveChangesAsync();
    }
}