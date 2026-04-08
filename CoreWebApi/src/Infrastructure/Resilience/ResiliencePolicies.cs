using System.ServiceModel;
using Polly;
using Polly.CircuitBreaker;

namespace CoreWebApi.Infrastructure.Resilience;

public static class ResiliencePolicies
{
    public static IAsyncPolicy CreateSoapRetryPolicy(int retryCount = 3) =>
        Policy
            .Handle<CommunicationException>()
            .Or<TimeoutException>()
            .Or<EndpointNotFoundException>()
            .WaitAndRetryAsync(
                retryCount,
                attempt => TimeSpan.FromSeconds(Math.Pow(2, attempt)),
                onRetry: (exception, delay, attempt, _) =>
                {
                    // retry attempt: {attempt}, delay: {delay}, reason: {exception.Message}
                });

    public static IAsyncPolicy CreateSoapCircuitBreakerPolicy(
        int exceptionsAllowedBeforeBreaking = 5,
        int breakDurationSeconds = 30) =>
        Policy
            .Handle<CommunicationException>()
            .Or<TimeoutException>()
            .CircuitBreakerAsync(
                exceptionsAllowedBeforeBreaking,
                TimeSpan.FromSeconds(breakDurationSeconds));

    public static IAsyncPolicy CreateCombinedPolicy(int retryCount = 3,
        int circuitBreakerThreshold = 5,
        int breakDurationSeconds = 30) =>
        Policy.WrapAsync(
            CreateSoapRetryPolicy(retryCount),
            CreateSoapCircuitBreakerPolicy(circuitBreakerThreshold, breakDurationSeconds));
}
