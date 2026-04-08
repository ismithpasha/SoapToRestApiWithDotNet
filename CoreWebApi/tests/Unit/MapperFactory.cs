using AutoMapper;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace CoreWebApi.Tests.Unit;

internal static class MapperFactory
{
    internal static IMapper Create(Action<IMapperConfigurationExpression> configure)
    {
        var services = new ServiceCollection();
        services.AddLogging();
        services.AddAutoMapper(configure);
        return services.BuildServiceProvider().GetRequiredService<IMapper>();
    }
}
