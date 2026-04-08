using System.Net;
using CoreWebApi.Domain.Exceptions;
using CoreWebApi.Middleware;
using FluentAssertions;
using FluentValidation;
using FluentValidation.Results;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging.Abstractions;

namespace CoreWebApi.Tests.Unit.Middleware;

public class ExceptionHandlingMiddlewareTests
{
    private static ExceptionHandlingMiddleware CreateSut(RequestDelegate next) =>
        new(next, NullLogger<ExceptionHandlingMiddleware>.Instance);

    private static DefaultHttpContext CreateContext()
    {
        var context = new DefaultHttpContext();
        context.Response.Body = new MemoryStream();
        return context;
    }

    [Fact]
    public async Task InvokeAsync_NotFoundException_Returns404()
    {
        var sut = CreateSut(_ => throw new NotFoundException("Article", 1));
        var context = CreateContext();

        await sut.InvokeAsync(context);

        context.Response.StatusCode.Should().Be((int)HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task InvokeAsync_ValidationException_Returns422()
    {
        var failures = new List<ValidationFailure>
        {
            new("Title", "Title is required")
        };
        var sut     = CreateSut(_ => throw new ValidationException(failures));
        var context = CreateContext();

        await sut.InvokeAsync(context);

        context.Response.StatusCode.Should().Be((int)HttpStatusCode.UnprocessableEntity);
    }

    [Fact]
    public async Task InvokeAsync_SoapFaultException_Returns502()
    {
        var sut     = CreateSut(_ => throw new SoapFaultException("Remote service error"));
        var context = CreateContext();

        await sut.InvokeAsync(context);

        context.Response.StatusCode.Should().Be((int)HttpStatusCode.BadGateway);
    }

    [Fact]
    public async Task InvokeAsync_TimeoutException_Returns408()
    {
        var sut     = CreateSut(_ => throw new TimeoutException("Timed out"));
        var context = CreateContext();

        await sut.InvokeAsync(context);

        context.Response.StatusCode.Should().Be((int)HttpStatusCode.RequestTimeout);
    }

    [Fact]
    public async Task InvokeAsync_UnhandledException_Returns500()
    {
        var sut     = CreateSut(_ => throw new InvalidOperationException("Unexpected"));
        var context = CreateContext();

        await sut.InvokeAsync(context);

        context.Response.StatusCode.Should().Be((int)HttpStatusCode.InternalServerError);
    }

    [Fact]
    public async Task InvokeAsync_NoException_PassesThrough()
    {
        var sut     = CreateSut(_ => Task.CompletedTask);
        var context = CreateContext();

        await sut.InvokeAsync(context);

        context.Response.StatusCode.Should().Be(200);
    }

    [Fact]
    public async Task InvokeAsync_ResponseBody_ContainsJsonProblemDetail()
    {
        var sut     = CreateSut(_ => throw new NotFoundException("Comment", 7));
        var context = CreateContext();

        await sut.InvokeAsync(context);

        context.Response.Body.Seek(0, SeekOrigin.Begin);
        var body = await new StreamReader(context.Response.Body).ReadToEndAsync();
        body.Should().Contain("title");
        body.Should().Contain("status");
        body.Should().Contain("404");
    }
}
