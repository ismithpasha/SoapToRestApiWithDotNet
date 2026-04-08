namespace CoreWebApi.Infrastructure.Options;

public class SoapOptions
{
    public const string Section = "Soap";
    public string EndpointUrl { get; set; } = "http://localhost:49676/BlogService.svc";
    public int TimeoutSeconds { get; set; } = 30;
    public int MaxReceivedMessageSizeMb { get; set; } = 5;
    public int RetryCount { get; set; } = 3;
    public int CircuitBreakerThreshold { get; set; } = 5;
    public int CircuitBreakerBreakDurationSeconds { get; set; } = 30;
}
