
using Microsoft.Data.SqlClient;
using System.Net;
using System.Text.Json;

namespace TaskFlow.API.Middleware;

public class ExceptionHandlingMiddleware(
    RequestDelegate next,
    ILogger<ExceptionHandlingMiddleware> logger)
{
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await next(context);
        }
        catch (KeyNotFoundException ex)
        {
            context.Response.StatusCode = (int)HttpStatusCode.NotFound;
            await WriteError(context, ex.Message);
        }
        catch (UnauthorizedAccessException ex)
        {
            context.Response.StatusCode = (int)HttpStatusCode.Unauthorized;
            await WriteError(context, ex.Message);
        }
        catch (InvalidOperationException ex)
        {
            context.Response.StatusCode = (int)HttpStatusCode.Conflict;
            await WriteError(context, ex.Message);
        }
        catch (ArgumentException ex)
        {
            context.Response.StatusCode = (int)HttpStatusCode.BadRequest;
            await WriteError(context, ex.Message);
        }
        catch (SqlException ex)
        {
            logger.LogError(ex, "Database operation failed");
            context.Response.StatusCode = (int)HttpStatusCode.ServiceUnavailable;
            await WriteError(context,
                "The database operation failed. Check the database connection and try again.");
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Unexpected application error");
            context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;
            await WriteError(context,
                "An unexpected error occurred. Please try again.");
        }
    }

    private static async Task WriteError(
        HttpContext context, string message)
    {
        context.Response.ContentType = "application/json";
        await context.Response.WriteAsync(
            JsonSerializer.Serialize(new { error = message }));
    }
}
