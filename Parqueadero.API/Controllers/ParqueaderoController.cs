using Microsoft.AspNetCore.Mvc;
using Parqueadero.API.DTOs.request;
using Parqueadero.API.DTOs.response;
using Parqueadero.API.Handlers;
using Parqueadero.Application.UseCases;
using Parqueadero.Domain.Entities;

namespace Parqueadero.API.Controllers;

[ApiController]
[Route("parqueadero")]
public class ParqueaderoController(
    ParqueaderoHandler parqueaderoHandler,
    ParqueaderoConfig config
) : ControllerBase
{
    [HttpGet("config")]
    public IActionResult GetConfig()
    {
        var response = new ParqueaderoConfigResponse
        {
            CapacidadCarros = config.CapacidadCarros,
            CapacidadMotos = config.CapacidadMotos,
            TarifaHoraCarro = config.TarifaCarro,
            TarifaHoraMoto = config.TarifaMoto
        };

        return Ok(response);
    }
    
    [HttpPost("entrada")]
    public async Task<IActionResult> RegistrarEntrada([FromBody] RegistrarEntradaRequest request)
    {
        await parqueaderoHandler.RegistrarEntrada(request.Placa, request.TipoVehiculo);
        return Ok(new { mensaje = "Entrada registrada exitosamente" });
    }

    [HttpPost("salida")]
    public async Task<IActionResult> RegistrarSalida([FromBody] RegistrarSalidaRequest request)
    {
        await parqueaderoHandler.RegistrarSalida(request.Placa);
        return Ok(new { mensaje = "Salida registrada exitosamente" });
    }
    
    [HttpGet("activos")]
    public async Task<IActionResult> ObtenerParqueosActivos([FromQuery] TipoVehiculo? tipoVehiculo)
    {
        var parqueos = await parqueaderoHandler.ObtenerParqueosActivos(tipoVehiculo);
        return Ok(parqueos);
    }
    
    [HttpGet("cobro")]
    public async Task<IActionResult> ObtenerCobro([FromBody] ObtenerCobroRequest request)
    {
        var cobro = await parqueaderoHandler.ObtenerCobro(request.Placa);
        return Ok(cobro);
    }
}