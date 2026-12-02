using System.Data.Common;
using BootcampCLTNoviembre.Domain.Common;
using FluentValidation;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.EntityFrameworkCore.Storage;

namespace BootcampCLTNoviembre.Api.Middleware;

internal sealed class GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
    {
        IResult result = exception switch
        {
            ValidationException validation => Results.ValidationProblem(
                validation.Errors
                    .GroupBy(e => e.PropertyName)
                    .ToDictionary(g => g.Key, g => g.Select(e => e.ErrorMessage).ToArray()),
                title: "Error de validación"),

            DomainException domain => Results.Problem(
                detail: domain.Message,
                statusCode: StatusCodes.Status400BadRequest,
                title: "Regla de negocio no cumplida"),

            BadHttpRequestException badRequest => Results.Problem(
                detail: "El cuerpo de la petición no es válido. Revise que el JSON esté bien formado y que los tipos de datos sean correctos.",
                statusCode: badRequest.StatusCode,
                title: "Petición inválida"),

            DbException or RetryLimitExceededException => Results.Problem(
                detail: "No se pudo conectar con la base de datos. Intente más tarde.",
                statusCode: StatusCodes.Status503ServiceUnavailable,
                title: "Base de datos no disponible"),

            _ => Results.Problem(
                detail: "Ocurrió un error inesperado.",
                statusCode: StatusCodes.Status500InternalServerError,
                title: "Error interno")
        };

        if (exception is not (ValidationException or DomainException or BadHttpRequestException))
            logger.LogError(exception, "Error no controlado: {Message}", exception.Message);

        await result.ExecuteAsync(httpContext);
        return true;
    }
}