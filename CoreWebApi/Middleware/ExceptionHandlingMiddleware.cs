using System.Net;
using System.Text.Json;
using CoreWebApi.Domain.Exceptions;
using FluentValidation;

namespace CoreWebApi.Middleware;

public class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;

    public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unhandled exception: {Message}", ex.Message);
            await HandleExceptionAsync(context, ex);
        }
    }

    private static Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        var (statusCode, title, detail) = exception switch
        {
            NotFoundException nfe =>
                (HttpStatusCode.NotFound, "Resource Not Found", nfe.Message),

            ValidationException ve =>
                (HttpStatusCode.UnprocessableEntity, "Validation Failed",
                    string.Join("; ", ve.Errors.Select(e => e.ErrorMessage))),

            SoapFaultException sfe =>
                (HttpStatusCode.BadGateway, "Upstream Service Error", sfe.Message),

            System.ServiceModel.FaultException fe =>
                (HttpStatusCode.BadGateway, "SOAP Fault", fe.Message),

            System.ServiceModel.CommunicationException ce =>
                (HttpStatusCode.ServiceUnavailable, "Service Unavailable", ce.Message),

            TimeoutException te =>
                (HttpStatusCode.RequestTimeout, "Request Timeout", te.Message),

            DomainException de =>
                (HttpStatusCode.BadRequest, "Domain Error", de.Message),

            _ => (HttpStatusCode.InternalServerError, "Internal Server Error",
                    "An unexpected error occurred.")
        };

        context.Response.ContentType = "application/problem+json";
        context.Response.StatusCode  = (int)statusCode;

        var problem = new
        {
            type     = $"https://httpstatuses.com/{(int)statusCode}",
            title,
            status   = (int)statusCode,
            detail,
            traceId  = context.TraceIdentifier
        };

        return context.Response.WriteAsync(
            JsonSerializer.Serialize(problem, new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase }));
    }
}
