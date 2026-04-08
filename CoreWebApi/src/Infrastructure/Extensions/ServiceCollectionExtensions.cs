using System.ServiceModel;
using CoreWebApi.Application.Interfaces;
using CoreWebApi.Application.Mappings;
using CoreWebApi.Application.Services;
using CoreWebApi.Domain.Interfaces;
using CoreWebApi.Infrastructure.Mappings;
using CoreWebApi.Infrastructure.Options;
using CoreWebApi.Infrastructure.Repositories;
using CoreWebApi.Infrastructure.Resilience;
using CoreWebApi.Infrastructure.Soap.Contracts;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Polly;

namespace CoreWebApi.Infrastructure.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.Configure<SoapOptions>(configuration.GetSection(SoapOptions.Section));

        services.AddSingleton(sp =>
        {
            var opts = sp.GetRequiredService<IOptions<SoapOptions>>().Value;
            var binding = new BasicHttpBinding
            {
                MaxReceivedMessageSize = opts.MaxReceivedMessageSizeMb * 1024L * 1024L,
                SendTimeout    = TimeSpan.FromSeconds(opts.TimeoutSeconds),
                ReceiveTimeout = TimeSpan.FromSeconds(opts.TimeoutSeconds),
                OpenTimeout    = TimeSpan.FromSeconds(opts.TimeoutSeconds),
                CloseTimeout   = TimeSpan.FromSeconds(opts.TimeoutSeconds)
            };
            var endpoint = new EndpointAddress(opts.EndpointUrl);
            return new ChannelFactory<IBlogServiceContract>(binding, endpoint);
        });

        services.AddTransient<IBlogServiceContract>(sp =>
            sp.GetRequiredService<ChannelFactory<IBlogServiceContract>>().CreateChannel());

        services.AddSingleton<IAsyncPolicy>(sp =>
        {
            var opts = sp.GetRequiredService<IOptions<SoapOptions>>().Value;
            return ResiliencePolicies.CreateCombinedPolicy(
                opts.RetryCount,
                opts.CircuitBreakerThreshold,
                opts.CircuitBreakerBreakDurationSeconds);
        });

        services.AddAutoMapper(cfg =>
        {
            cfg.AddProfile<SoapMappingProfile>();
            cfg.AddProfile<ApplicationMappingProfile>();
        });

        services.AddScoped<IArticleRepository, ArticleRepository>();
        services.AddScoped<IAuthorRepository,  AuthorRepository>();
        services.AddScoped<ICategoryRepository, CategoryRepository>();
        services.AddScoped<ICommentRepository, CommentRepository>();

        services.AddScoped<IArticleService,  ArticleService>();
        services.AddScoped<IAuthorService,   AuthorService>();
        services.AddScoped<ICategoryService, CategoryService>();
        services.AddScoped<ICommentService,  CommentService>();

        return services;
    }
}
