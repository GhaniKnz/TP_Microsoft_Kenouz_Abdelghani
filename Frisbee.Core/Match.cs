using System.Text.Json.Serialization;

namespace Frisbee.Core;

public class Match
{
    // mappe e2.json → Home/Away
    [JsonPropertyName("equipeDomicile")]
    public Team HomeTeam { get; set; } = new();

    [JsonPropertyName("equipeExterieure")]
    public Team AwayTeam { get; set; } = new();
}

public class Team
{
    [JsonPropertyName("nom")]
    public string Name { get; set; } = "";

    [JsonPropertyName("buts")]
    public List<Goal> Goals { get; set; } = new();
}

public class Goal
{
    [JsonPropertyName("buteur")]
    public string Scorer { get; set; } = "";

    [JsonPropertyName("score")]
    public int Score { get; set; }
}