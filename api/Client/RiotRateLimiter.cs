using System.Collections.Concurrent;

namespace api.Client;

public class RiotRateLimiter
{
    private readonly (int Limit, TimeSpan Window)[] _userLimits;
    private readonly (int Limit, TimeSpan Window)[] _backgroundLimits;
    private readonly ConcurrentDictionary<string, Bucket> _buckets = new();

    public RiotRateLimiter()
    {
        var perSecond = EnvInt("RIOT_RATE_PER_SECOND", 20);
        var perTwoMinutes = EnvInt("RIOT_RATE_PER_2MIN", 100);
        var share = Math.Clamp(EnvDouble("CRAWLER_RATE_SHARE", 0.7), 0.1, 1.0);

        _userLimits = new[]
        {
            (Math.Max(perSecond - 1, 1), TimeSpan.FromSeconds(1)),
            (Math.Max(perTwoMinutes - 2, 1), TimeSpan.FromMinutes(2))
        };
        _backgroundLimits = new[]
        {
            (Math.Max((int)(perSecond * share), 1), TimeSpan.FromSeconds(1)),
            (Math.Max((int)(perTwoMinutes * share), 1), TimeSpan.FromMinutes(2))
        };
    }

    private static int EnvInt(string name, int fallback) =>
        int.TryParse(Environment.GetEnvironmentVariable(name), out var v) && v > 0 ? v : fallback;

    private static double EnvDouble(string name, double fallback) =>
        double.TryParse(Environment.GetEnvironmentVariable(name), System.Globalization.NumberStyles.Float,
            System.Globalization.CultureInfo.InvariantCulture, out var v) ? v : fallback;

    private Bucket For(string region) => _buckets.GetOrAdd(region, _ => new Bucket());

    public async Task WaitBackgroundAsync(string region, CancellationToken ct = default)
    {
        var bucket = For(region);
        while (true)
        {
            var wait = bucket.TryAcquire(_backgroundLimits);
            if (wait <= TimeSpan.Zero) return;
            await Task.Delay(wait, ct);
        }
    }

    public async Task<bool> TryWaitUserAsync(string region, TimeSpan maxWait, CancellationToken ct = default)
    {
        var bucket = For(region);
        var deadline = DateTime.UtcNow + maxWait;
        while (true)
        {
            var wait = bucket.TryAcquire(_userLimits);
            if (wait <= TimeSpan.Zero) return true;
            if (DateTime.UtcNow + wait > deadline) return false;
            await Task.Delay(wait, ct);
        }
    }

    private class Bucket
    {
        private readonly object _gate = new();
        private readonly List<DateTime> _history = new();

        public TimeSpan TryAcquire((int Limit, TimeSpan Window)[] limits)
        {
            lock (_gate)
            {
                var now = DateTime.UtcNow;
                var longest = limits.Max(l => l.Window);
                _history.RemoveAll(t => now - t > longest);

                var wait = TimeSpan.Zero;
                foreach (var (limit, window) in limits)
                {
                    var inWindow = _history.Where(t => now - t < window).ToList();
                    if (inWindow.Count >= limit)
                    {
                        var w = inWindow[inWindow.Count - limit] + window - now;
                        if (w > wait) wait = w;
                    }
                }

                if (wait <= TimeSpan.Zero) _history.Add(now);
                return wait;
            }
        }
    }
}
