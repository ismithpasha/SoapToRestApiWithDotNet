using System.Security.Claims;
using System.Text.Encodings.Web;
using CoreWebApi.Infrastructure.Soap.Contracts;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace CoreWebApi.Tests.Integration.Infrastructure;

public class BlogApiFactory : WebApplicationFactory<Program>
{
    public const string ReadScope     = "blog.read";
    public const string WriteScope    = "blog.write";
    public const string DeleteScope   = "blog.delete";
    public const string ModerateScope = "blog.moderate";

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.ConfigureServices(services =>
        {
            // Replace the real SOAP channel factory and client with the mock
            var descriptor = services.SingleOrDefault(
                d => d.ServiceType == typeof(IBlogServiceContract));
            if (descriptor is not null)
                services.Remove(descriptor);

            services.AddTransient<IBlogServiceContract, MockBlogServiceContract>();

            // Replace JWT auth with a test scheme that reads scope from a custom header
            services.AddAuthentication(TestAuthHandler.SchemeName)
                .AddScheme<AuthenticationSchemeOptions, TestAuthHandler>(
                    TestAuthHandler.SchemeName, _ => { });
        });
    }

    public HttpClient CreateClientWithScopes(params string[] scopes)
    {
        var client = CreateClient();
        client.DefaultRequestHeaders.Add(TestAuthHandler.ScopeHeader, string.Join(" ", scopes));
        return client;
    }

    public HttpClient CreateUnauthenticatedClient() => CreateClient();
}

public class TestAuthHandler : AuthenticationHandler<AuthenticationSchemeOptions>
{
    public const string SchemeName  = "TestAuth";
    public const string ScopeHeader = "X-Test-Scopes";

    public TestAuthHandler(
        IOptionsMonitor<AuthenticationSchemeOptions> options,
        ILoggerFactory logger,
        UrlEncoder encoder)
        : base(options, logger, encoder) { }

    protected override Task<AuthenticateResult> HandleAuthenticateAsync()
    {
        if (!Request.Headers.TryGetValue(ScopeHeader, out var scopeValues))
            return Task.FromResult(AuthenticateResult.Fail("No test scopes header"));

        var scopes = scopeValues.ToString().Split(' ', StringSplitOptions.RemoveEmptyEntries);
        var claims = scopes.Select(s => new Claim("scope", s)).ToList();
        claims.Add(new Claim(ClaimTypes.Name, "test-user"));

        var identity  = new ClaimsIdentity(claims, SchemeName);
        var principal = new ClaimsPrincipal(identity);
        var ticket    = new AuthenticationTicket(principal, SchemeName);

        return Task.FromResult(AuthenticateResult.Success(ticket));
    }
}
