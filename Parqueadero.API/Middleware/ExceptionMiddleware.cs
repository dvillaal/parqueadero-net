using System.Net;
using System.Text.Json;
using Parqueadero.Domain.Exceptions;

namespace Parqueadero.API.Middleware;

public class ExceptionMiddleware
{
    private readonly RequestDelegate _next;

    public ExceptionMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (DomainException ex)
        {
            Console.WriteLine($"DomainException capturada: {ex.GetType().Name} - {ex.Message}");
            await ManejarExcepcion(context, HttpStatusCode.BadRequest, ex.Message);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Exception capturada: {ex.GetType().Name} - {ex.Message}");
            await ManejarExcepcion(context, HttpStatusCode.InternalServerError, 
                "Ocurrió un error inesperado");
        }
    }

    private static async Task ManejarExcepcion(
        HttpContext context, HttpStatusCode statusCode, string mensaje)
    {
        context.Response.ContentType = "application/json";
        context.Response.StatusCode = (int)statusCode;

        var respuesta = new
        {
            status = (int)statusCode,
            mensaje = mensaje
        };

        await context.Response.WriteAsync(JsonSerializer.Serialize(respuesta));
    }
}