using Microsoft.AspNetCore.Http;
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;

namespace OpenCrafter.Core.Exceptions;

public class GlobalExceptionMiddleware
{
    private readonly RequestDelegate _next;

    public GlobalExceptionMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            await HandleExceptionAsync(context, ex);
        }
    }

    private static async Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        int statusCode;
        object response;

        var settings = new JsonSerializerSettings
        {
            ContractResolver = new CamelCasePropertyNamesContractResolver()
        };

        switch (exception)
        {
            case BusinessValidationException validationEx:
                statusCode = validationEx.StatusCode;
                response = new
                {
                    validationEx.ErrorCode,
                    validationEx.Message,
                    validationEx.Errors
                };
                break;

            case AppBaseException appEx:
                statusCode = appEx.StatusCode;
                response = new
                {
                    appEx.ErrorCode,
                    appEx.Message
                };
                break;

            default:
                statusCode = 500;
                response = new
                {
                    ErrorCode = "INTERNAL_SERVER_ERROR",
                    Message = "An unexpected error occurred."
                };
                break;
        }

        context.Response.ContentType = "application/json";
        context.Response.StatusCode = statusCode;

        await context.Response.WriteAsync(JsonConvert.SerializeObject(response, settings));
    }
}
