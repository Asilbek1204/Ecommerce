using Microsoft.AspNetCore.Http.HttpResults;
using System.Security.Authentication;
using WebApi.Shared.Exceptions;

namespace ECommerceApi1.Middlewares;

public class GlobalExceptionHandlingMiddleware(RequestDelegate next)
{
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {

            await next(context);

        }
        catch (NotFoundException ex)
        {
            context.Response.ContentType = "application/json";
            context.Response.StatusCode = StatusCodes.Status404NotFound;
            var result = new
            {
                error = "Resource not found.",
                details = ex.Message
            };
            await context.Response.WriteAsJsonAsync(result);
        }
        catch (BadRequestException ex)
        {
            context.Response.ContentType = "application/json";
            context.Response.StatusCode = StatusCodes.Status400BadRequest;
            var result = new
            {
                error = "Bad request.",
                details = ex.Message
            };
            await context.Response.WriteAsJsonAsync(result);

        }
        catch (AuthenticationException ex)
        {
            context.Response.ContentType = "application/json";
            context.Response.StatusCode = StatusCodes.Status401Unauthorized;
            var result = new
            {
                error = "Unauthorized access.",
                details = ex.Message
            };
            await context.Response.WriteAsJsonAsync(result);
        }
        catch(UnauthorizedAccessException ex)
        {
            context.Response.ContentType = "application/json";
            context.Response.StatusCode = StatusCodes.Status403Forbidden;
            var result = new
            {
                error = "Unauthorized access.",
                details = ex.Message
            };
            await context.Response.WriteAsJsonAsync(result);
        }
        catch (Exception ex)
        {
            await HandleExceptionAsync(context, ex);
        }
    }
    private Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        context.Response.ContentType = "application/json";
        context.Response.StatusCode = StatusCodes.Status500InternalServerError;
        var result = new
        {
            error = "An unexpected error occurred.",
            details = exception.Message
        };
        return context.Response.WriteAsJsonAsync(result);
    }

}
