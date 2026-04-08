using System.ServiceModel;
using CoreWebApi.Infrastructure.Resilience;
using FluentAssertions;
using Polly;
using Polly.CircuitBreaker;

namespace CoreWebApi.Tests.Unit.Resilience;

public class ResiliencePoliciesTests
{
    [Fact]
    public async Task RetryPolicy_RetriesOnCommunicationException()
    {
        int callCount = 0;
        var policy    = ResiliencePolicies.CreateSoapRetryPolicy(retryCount: 2);

        Func<Task> act = () => policy.ExecuteAsync(() =>
        {
            callCount++;
            if (callCount < 3)
                throw new CommunicationException("transient");
            return Task.CompletedTask;
        });

        await act.Should().NotThrowAsync();
        callCount.Should().Be(3);
    }

    [Fact]
    public async Task RetryPolicy_RetriesOnTimeoutException()
    {
        int callCount = 0;
        var policy    = ResiliencePolicies.CreateSoapRetryPolicy(retryCount: 2);

        Func<Task> act = () => policy.ExecuteAsync(() =>
        {
            callCount++;
            if (callCount < 3)
                throw new TimeoutException("timed out");
            return Task.CompletedTask;
        });

        await act.Should().NotThrowAsync();
        callCount.Should().Be(3);
    }

    [Fact]
    public async Task RetryPolicy_DoesNotRetry_OnUnrelatedExceptions()
    {
        int callCount = 0;
        var policy    = ResiliencePolicies.CreateSoapRetryPolicy(retryCount: 3);

        Func<Task> act = () => policy.ExecuteAsync(() =>
        {
            callCount++;
            throw new InvalidOperationException("not transient");
        });

        await act.Should().ThrowAsync<InvalidOperationException>();
        callCount.Should().Be(1);
    }

    [Fact]
    public async Task RetryPolicy_ExhaustsRetries_AndRethrows()
    {
        int callCount = 0;
        var policy    = ResiliencePolicies.CreateSoapRetryPolicy(retryCount: 2);

        Func<Task> act = () => policy.ExecuteAsync(() =>
        {
            callCount++;
            throw new CommunicationException("always fails");
        });

        await act.Should().ThrowAsync<CommunicationException>();
        callCount.Should().Be(3); // 1 original + 2 retries
    }

    [Fact]
    public async Task CircuitBreakerPolicy_OpensAfterThreshold()
    {
        var policy = ResiliencePolicies.CreateSoapCircuitBreakerPolicy(
            exceptionsAllowedBeforeBreaking: 2,
            breakDurationSeconds: 60);

        for (int i = 0; i < 2; i++)
        {
            try { await policy.ExecuteAsync(() => throw new CommunicationException("fail")); }
            catch (CommunicationException) { }
        }

        Func<Task> actAfterBreak = () => policy.ExecuteAsync(() => Task.CompletedTask);

        await actAfterBreak.Should().ThrowAsync<BrokenCircuitException>();
    }

    [Fact]
    public void CombinedPolicy_IsNotNull()
    {
        var policy = ResiliencePolicies.CreateCombinedPolicy();
        policy.Should().NotBeNull();
    }
}
