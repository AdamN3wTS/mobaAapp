using api.Client;
using Xunit;

namespace api.Tests;

public class RiotRateLimiterTests
{
    [Fact]
    public async Task User_FirstRequests_PassImmediately()
    {
        var limiter = new RiotRateLimiter();
        for (var i = 0; i < 19; i++)
            Assert.True(await limiter.TryWaitUserAsync("eun1", TimeSpan.Zero));
    }

    [Fact]
    public async Task User_ExceedingPerSecondLimit_IsRejectedWithoutWaiting()
    {
        var limiter = new RiotRateLimiter();
        for (var i = 0; i < 19; i++)
            await limiter.TryWaitUserAsync("eun1", TimeSpan.Zero);

        Assert.False(await limiter.TryWaitUserAsync("eun1", TimeSpan.Zero));
    }

    [Fact]
    public async Task Regions_HaveSeparateBudgets()
    {
        var limiter = new RiotRateLimiter();
        for (var i = 0; i < 19; i++)
            await limiter.TryWaitUserAsync("eun1", TimeSpan.Zero);

        Assert.True(await limiter.TryWaitUserAsync("europe", TimeSpan.Zero));
    }

    [Fact]
    public async Task Background_IsThrottledMoreThanUser()
    {
        var limiter = new RiotRateLimiter();
        var sw = System.Diagnostics.Stopwatch.StartNew();
        for (var i = 0; i < 14; i++)
            await limiter.WaitBackgroundAsync("eun1");
        Assert.True(sw.ElapsedMilliseconds < 500);

        await limiter.WaitBackgroundAsync("eun1");
        Assert.True(sw.ElapsedMilliseconds >= 500);
    }
}
