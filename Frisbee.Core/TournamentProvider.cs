using System.Net.Http.Json;
using System.Text.Json.Serialization;

namespace Frisbee.Core;

public class TournamentProvider : ITournamentProvider
{
    private readonly HttpClient _client;
    public TournamentProvider(HttpClient client) => _client = client;

    public async Task<IList<Match>?> GetMatches()
    {
        // URL fournie dans l'énoncé
        var url = "https://raw.githubusercontent.com/JLou/dotnet-course/refs/heads/main/e2.json";
        var resp = await _client.GetAsync(url);
        resp.EnsureSuccessStatusCode();
        var root = await resp.Content.ReadFromJsonAsync<Root>();
        return root?.Matches ?? new List<Match>();
    }

    // pour binder { "matches": [...] }
    private sealed class Root
    {
        [JsonPropertyName("matches")]
        public List<Match> Matches { get; set; } = new();
    }
}

public interface ITournamentProvider
{
    Task<IList<Match>?> GetMatches();
}