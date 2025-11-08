using System.Text.Json;
using DomainLayer.Exceptions;
using Shared.ErrorModels;

namespace TalabatDemo.CustomMiddlewares;

public class CustomExceptionHandlerMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<CustomExceptionHandlerMiddleware> _logger;
    
    public CustomExceptionHandlerMiddleware(RequestDelegate next, ILogger<CustomExceptionHandlerMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next.Invoke(context);
            await HandleNotFoundEndpointAsync();
        }
        catch (Exception e)
        {
            _logger.LogError(e.Message, "Something went wrong");

            await HandleExceptionAsync(e);
        }

        async Task HandleNotFoundEndpointAsync()
        {
            if (context.Response.StatusCode == StatusCodes.Status404NotFound)
            {
                var response = new ErrorToReturn()
                {
                    StatusCode = StatusCodes.Status404NotFound,
                    Message = $"Endpoint {context.Request.Path} is not found"
                };
                await context.Response.WriteAsJsonAsync(response);
            }
        }

        async Task HandleExceptionAsync(Exception e)
        {
            context.Response.StatusCode = e switch
            {
                NotFoundException => StatusCodes.Status404NotFound,
                _ => StatusCodes.Status500InternalServerError
            };
            // context.Response.ContentType = "application/json";
            
            var response = new ErrorToReturn()
            {
                StatusCode = StatusCodes.Status500InternalServerError,
                Message = e.Message
            };

            // var responseToReturn = JsonSerializer.Serialize(response);
            await context.Response.WriteAsJsonAsync(response);
        }
    }
}