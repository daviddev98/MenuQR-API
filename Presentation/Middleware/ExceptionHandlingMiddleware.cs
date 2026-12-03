using MenuQr.Api.Domain.Exceptions;
using Microsoft.AspNetCore.Mvc;
using Npgsql;

namespace MenuQr.Api.Presentation.Middleware;

public sealed class ExceptionHandlingMiddleware(
    RequestDelegate next,
    IHostEnvironment environment,
    ILogger<ExceptionHandlingMiddleware> logger)
{
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await next(context);
        }
        catch (AppException ex)
        {
            await WriteProblemAsync(context, ex.StatusCode, ex.Message);
        }
        catch (PostgresException pgEx)
        {
            var (status, detail) = pgEx.SqlState switch
            {
                PostgresErrorCodes.UniqueViolation => (StatusCodes.Status409Conflict, "Ya existe un registro con ese valor único."),
                PostgresErrorCodes.ForeignKeyViolation => (StatusCodes.Status400BadRequest, "Referencia relacional inválida."),
                PostgresErrorCodes.CheckViolation => (StatusCodes.Status400BadRequest, "Uno o más valores incumplen las reglas de validación."),
                _ => (
                    StatusCodes.Status500InternalServerError,
                    environment.IsDevelopment()
                        ? $"PostgreSQL ({pgEx.SqlState}): {pgEx.MessageText}"
                        : "Error al procesar la operación en PostgreSQL."
                )
            };

            if (status >= 500)
            {
                logger.LogError(pgEx, "PostgreSQL error {SqlState}: {Message}", pgEx.SqlState, pgEx.MessageText);
            }

            await WriteProblemAsync(context, status, detail);
        }
        catch (NpgsqlException npgEx)
        {
            logger.LogError(npgEx, "Error de conexión con PostgreSQL");
            var detail = environment.IsDevelopment()
                ? $"Error de conexión PostgreSQL: {npgEx.Message}"
                : "No se pudo conectar con la base de datos.";
            await WriteProblemAsync(context, StatusCodes.Status500InternalServerError, detail);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error no controlado en {Method} {Path}", context.Request.Method, context.Request.Path);
            var detail = environment.IsDevelopment() ? ex.Message : "Error interno del servidor.";
            await WriteProblemAsync(context, StatusCodes.Status500InternalServerError, detail);
        }
    }

    private static Task WriteProblemAsync(HttpContext context, int statusCode, string detail)
    {
        context.Response.StatusCode = statusCode;
        context.Response.ContentType = "application/problem+json";

        var problem = new ProblemDetails
        {
            Status = statusCode,
            Title = statusCode switch
            {
                400 => "Solicitud inválida",
                401 => "No autenticado",
                403 => "Acceso denegado",
                404 => "Recurso no encontrado",
                409 => "Conflicto de datos",
                _ => "Error interno"
            },
            Detail = detail,
            Instance = context.Request.Path
        };

        return context.Response.WriteAsJsonAsync(problem);
    }
}
