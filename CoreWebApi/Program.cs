using CoreWebApi.Infrastructure.Extensions;
using CoreWebApi.Middleware;
using FluentValidation;
using FluentValidation.AspNetCore;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using NSwag.AspNetCore;
using System.Reflection;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.AddFluentValidationAutoValidation();
builder.Services.AddValidatorsFromAssembly(
    Assembly.Load("CoreWebApi.Application"));

builder.Services.Configure<ApiBehaviorOptions>(options =>
{
    options.InvalidModelStateResponseFactory = context =>
    {
        var errors = context.ModelState
            .Where(e => e.Value?.Errors.Count > 0)
            .SelectMany(e => e.Value!.Errors.Select(err => err.ErrorMessage))
            .ToArray();

        var result = new ObjectResult(new
        {
            type   = "https://httpstatuses.com/422",
            title  = "Validation Failed",
            status = 422,
            errors
        }) { StatusCode = 422 };
        return result;
    };
});

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        var signingKey = builder.Configuration["Jwt:SigningKey"];

        if (!string.IsNullOrEmpty(signingKey))
        {
            // Development: validate against a local symmetric key — no IdP required.
            options.TokenValidationParameters = new TokenValidationParameters
            {
                ValidateIssuer           = true,
                ValidIssuer              = builder.Configuration["Jwt:Issuer"] ?? "blog-api-dev",
                ValidateAudience         = true,
                ValidAudience            = builder.Configuration["Jwt:Audience"],
                ValidateLifetime         = true,
                ValidateIssuerSigningKey = true,
                IssuerSigningKey         = new SymmetricSecurityKey(
                    System.Text.Encoding.UTF8.GetBytes(signingKey))
            };
        }
        else
        {
            // Production: discover keys from the OIDC Authority (Auth0, Keycloak, Azure AD, …).
            options.Authority = builder.Configuration["Jwt:Authority"];
            options.Audience  = builder.Configuration["Jwt:Audience"];
            options.TokenValidationParameters = new TokenValidationParameters
            {
                ValidateIssuer           = true,
                ValidateAudience         = true,
                ValidateLifetime         = true,
                ValidateIssuerSigningKey = true
            };
        }
    });

builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("ReadPolicy",     p => p.RequireClaim("scope", "blog.read"));
    options.AddPolicy("WritePolicy",    p => p.RequireClaim("scope", "blog.write"));
    options.AddPolicy("DeletePolicy",   p => p.RequireClaim("scope", "blog.delete"));
    options.AddPolicy("ModeratePolicy", p => p.RequireClaim("scope", "blog.moderate"));
});

builder.Services.AddInfrastructure(builder.Configuration);

builder.Services.AddOpenApiDocument(config =>
{
    config.Title       = "Blog REST API";
    config.Version     = "v1";
    config.Description = "REST facade over WCF BlogService SOAP API";
    config.AddSecurity("Bearer", [], new NSwag.OpenApiSecurityScheme
    {
        Type        = NSwag.OpenApiSecuritySchemeType.Http,
        Scheme      = "bearer",
        BearerFormat = "JWT",
        Description  = "Enter JWT Bearer token"
    });
});

var app = builder.Build();

app.UseMiddleware<ExceptionHandlingMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.UseOpenApi();
    app.UseSwaggerUi();
}

app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

app.Run();

public partial class Program { }
