using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Json;
using System.Collections.Concurrent;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using api.IDbServices;
using api.Models;
using api.Models.Account;
using api.Models.Match;
using api.Models.Timeline;
using api.Models.Rank;
using api.Models.Region;
using Microsoft.Extensions.Configuration;

namespace api.Client
{
    public class RiotClient : IRiotClient
    {
        private readonly HttpClient _httpClient;
        private readonly string _apiKey;
        private readonly RiotRateLimiter _rateLimiter;
        private readonly IMatchDbService _matchDbSerice;
        public RiotClient(IMatchDbService matchDbService,HttpClient httpClient, IConfiguration configuration,RiotRateLimiter riotRateLimiter)
        {
            _httpClient = httpClient;
            _apiKey = Environment.GetEnvironmentVariable("RIOT_API_KEY") 
                      ?? configuration["RIOT_API_KEY"] 
                      ?? string.Empty;
            _httpClient.DefaultRequestHeaders.Add("X-Riot-Token",_apiKey);
            _rateLimiter=riotRateLimiter;
            _matchDbSerice=matchDbService;

            
        }

        private async Task<ResponseRiotDto<T?>> GetAsync<T>(string url, bool IsBcg = false)
        {
            const int maxAttempts = 3;

            for (int attempt = 1; ; attempt++)
            {
                var region = new Uri(url).Host.Split('.')[0];
                if (IsBcg)
                {
                    await _rateLimiter.WaitBackgroundAsync(region);
                }
                else if (!await _rateLimiter.TryWaitUserAsync(region, TimeSpan.FromSeconds(3)))
                {
                    Console.WriteLine($"[RIOT] limit zajęty, pomijam {url.Split('?')[0]}");
                    return new ResponseRiotDto<T?> { StatusCode = System.Net.HttpStatusCode.TooManyRequests };
                }

                using var response = await _httpClient.GetAsync(url);

                if (response.IsSuccessStatusCode)
                {
                    return new ResponseRiotDto<T?>
                    {
                        StatusCode = response.StatusCode,
                        Data = await response.Content.ReadFromJsonAsync<T>()
                    };
                }

                var code = (int)response.StatusCode;
                var wait = response.Headers.RetryAfter?.Delta ?? TimeSpan.FromSeconds(attempt * 2);

                bool retryable = code == 429 || code >= 500;
                bool tooLongForUser = !IsBcg && wait > TimeSpan.FromSeconds(2);

                if (!retryable || attempt >= maxAttempts || tooLongForUser)
                {
                    Console.WriteLine($"[RIOT] {code} {url.Split('?')[0]} (próba {attempt}) {await response.Content.ReadAsStringAsync()}");
                    return new ResponseRiotDto<T?> { StatusCode = response.StatusCode };
                }

                Console.WriteLine($"[RIOT] {code} {url.Split('?')[0]} – ponawiam za {wait.TotalSeconds}s (próba {attempt}/{maxAttempts})");
                await Task.Delay(wait);
            }
        }

        public Task<ResponseRiotDto<AccountDto?>> GetAccountByRiotIdAsync(string gameName, string tagLine,bool IsBcg=false) =>
            GetAsync<AccountDto>($"https://europe.api.riotgames.com/riot/account/v1/accounts/by-riot-id/{Uri.EscapeDataString(gameName)}/{Uri.EscapeDataString(tagLine)}",IsBcg);
        public Task<ResponseRiotDto<SummonerDto?>> GetSummonerByPuuidAsync(string platform, string puuid,bool IsBcg=false) =>
            GetAsync<SummonerDto>($"https://{platform}.api.riotgames.com/lol/summoner/v4/summoners/by-puuid/{puuid}",IsBcg);

        public Task<ResponseRiotDto<List<string>?>> GetRecentMatchIdsAsync(string region, string puuid, int count = 10,bool IsBcg=false) =>
            GetAsync<List<string>>($"https://{region}.api.riotgames.com/lol/match/v5/matches/by-puuid/{puuid}/ids?start=0&count={count}",IsBcg);
        public async Task<ResponseRiotDto<List<string>?>> GetMatchIdsForCrawlerAsync(
            string region, string puuid, DateTime? since = null, int count = 100, bool IsBcg = false)
        {
            var dd = await GetCurrentVersionAsync();
            var startTime = await _matchDbSerice.GetFirstMatchInCurrnetPatch(dd!);

            return await GetAsync<List<string>>(
                $"https://{region}.api.riotgames.com/lol/match/v5/matches/by-puuid/{puuid}/ids" +
                $"?queue=420&startTime={startTime}&start=0&count={count}", IsBcg);
        }
        public Task<ResponseRiotDto<List<RankDto?>>> GetRanksByPuuidAsync(string region, string puuid,bool IsBcg=false) =>
            GetAsync<List<RankDto?>>($"https://{region}.api.riotgames.com/lol/league/v4/entries/by-puuid/{puuid}",IsBcg);
        public Task<ResponseRiotDto<RegionDto?>> GetActiveRegionByPuuidAsync(string puuid,bool IsBcg=false) =>
            GetAsync<RegionDto?>($"https://europe.api.riotgames.com/riot/account/v1/region/by-game/lol/by-puuid/{puuid}",IsBcg);
         public Task<ResponseRiotDto<List<RankDto>?>> GetSummonersByRegionQueueTierDivisionAsync(string region,string queue,string tier,string division,int page,bool IsBcg=false) =>
            GetAsync<List<RankDto>?>($"https://{region}.api.riotgames.com/lol/league/v4/entries/{queue}/{tier}/{division}?page={page}",IsBcg);

        public Task<ResponseRiotDto<MatchDto>> GetMatchAsync(string matchId,bool IsBcg=false)
        => GetAsync<MatchDto>($"https://europe.api.riotgames.com/lol/match/v5/matches/{matchId}",IsBcg);
        public Task<ResponseRiotDto<TimelineDto?>> GetMatchTimelineAsync(string matchId, bool IsBcg = false)
        => GetAsync<TimelineDto>($"https://europe.api.riotgames.com/lol/match/v5/matches/{matchId}/timeline", IsBcg);
        private static readonly ConcurrentDictionary<string, HashSet<int>> _completedItemsCache = new();

        public async Task<HashSet<int>> GetCompletedItemIdsAsync(string patch)
        {
            if (_completedItemsCache.TryGetValue(patch, out var cached)) return cached;

            try
            {
                var versions = await _httpClient.GetFromJsonAsync<List<string>>("https://ddragon.leagueoflegends.com/api/versions.json");
                var version = versions?.FirstOrDefault(v => v.StartsWith(patch + "."));
                if (version == null) return new HashSet<int>();

                using var doc = JsonDocument.Parse(
                    await _httpClient.GetStringAsync($"https://ddragon.leagueoflegends.com/cdn/{version}/data/en_US/item.json"));

                static List<string?> TagsOf(JsonElement e) => e.TryGetProperty("tags", out var t)
                    ? t.EnumerateArray().Select(x => x.GetString()).ToList()
                    : new List<string?>();

                var data = doc.RootElement.GetProperty("data");
                var bootIds = data.EnumerateObject()
                    .Where(x => TagsOf(x.Value).Contains("Boots"))
                    .Select(x => x.Name)
                    .ToHashSet();

                var result = new HashSet<int>();
                foreach (var item in data.EnumerateObject())
                {
                    var v = item.Value;
                    var tags = TagsOf(v);
                    var builtFrom = v.TryGetProperty("from", out var f) && f.GetArrayLength() > 0;
                    var fromBoots = builtFrom && f.EnumerateArray().Any(x => bootIds.Contains(x.GetString() ?? ""));
                    var buildsInto = v.TryGetProperty("into", out var i) && i.GetArrayLength() > 0;
                    var onSummonersRift = v.TryGetProperty("maps", out var m) && m.TryGetProperty("11", out var sr) && sr.GetBoolean();
                    var inStore = !v.TryGetProperty("inStore", out var st) || st.ValueKind != JsonValueKind.False;
                    var hasGold = v.TryGetProperty("gold", out var g);
                    var purchasable = hasGold && g.TryGetProperty("purchasable", out var pu) && pu.GetBoolean();
                    var total = hasGold && g.TryGetProperty("total", out var tot) ? tot.GetInt32() : 0;

                    if (builtFrom && !fromBoots && !buildsInto && onSummonersRift && purchasable && inStore
                        && total >= 1000 && !v.TryGetProperty("requiredAlly", out _)
                        && !tags.Contains("Boots") && !tags.Contains("Consumable") && !tags.Contains("Trinket")
                        && int.TryParse(item.Name, out var id))
                    {
                        result.Add(id);
                    }
                }

                if (result.Count > 0) _completedItemsCache[patch] = result;
                return result;
            }
            catch (Exception ex) when (ex is HttpRequestException or JsonException or KeyNotFoundException)
            {
                Console.WriteLine($"[DDRAGON] Nie udało się pobrać itemów dla {patch}: {ex.Message}");
                return new HashSet<int>();
            }
        }

        public async Task<string?> GetCurrentVersionAsync()
        {
            using var response = await _httpClient.GetAsync("https://ddragon.leagueoflegends.com/api/versions.json");
            if (!response.IsSuccessStatusCode)
            {
                return null;
            }
            var list = await response.Content.ReadFromJsonAsync<List<string>>();
            var version = list.First();
            var versionTab = version.Split('.');
            var ver = $"{versionTab[0]}.{versionTab[1]}";
            return ver;
        } 
    }
}