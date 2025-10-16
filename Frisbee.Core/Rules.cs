using System.Linq;

namespace Frisbee.Core;

public class Rules : IRules
{
    public string GetTopScorer(IEnumerable<Match> matches)
    {
        var scorers = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);

        foreach (var match in matches)
        {
            foreach (var g in match.HomeTeam.Goals)
                scorers[g.Scorer] = scorers.GetValueOrDefault(g.Scorer, 0) + 1;

            foreach (var g in match.AwayTeam.Goals)
                scorers[g.Scorer] = scorers.GetValueOrDefault(g.Scorer, 0) + 1;
        }

        return scorers.Count == 0 ? "N/A" : scorers.MaxBy(x => x.Value).Key;
    }

    public string GetBestDefense(IEnumerable<Match> matches)
    {
        var conceded = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);

        foreach (var m in matches)
        {
            var homeConceded = m.AwayTeam.Goals.Sum(g => g.Score);
            var awayConceded = m.HomeTeam.Goals.Sum(g => g.Score);

            conceded[m.HomeTeam.Name] = conceded.GetValueOrDefault(m.HomeTeam.Name, 0) + homeConceded;
            conceded[m.AwayTeam.Name] = conceded.GetValueOrDefault(m.AwayTeam.Name, 0) + awayConceded;
        }

        return conceded.Count == 0 ? "N/A" : conceded.MinBy(x => x.Value).Key;
    }

    public string GetMostWinningTeam(IEnumerable<Match> matches)
    {
        var wins = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);

        foreach (var m in matches)
        {
            var homeScore = m.HomeTeam.Goals.Sum(g => g.Score);
            var awayScore = m.AwayTeam.Goals.Sum(g => g.Score);

            if (homeScore == awayScore) continue; // nul → pas de vainqueur

            var winner = homeScore > awayScore ? m.HomeTeam.Name : m.AwayTeam.Name;
            wins[winner] = wins.GetValueOrDefault(winner, 0) + 1;
        }

        return wins.Count == 0 ? "N/A" : wins.MaxBy(x => x.Value).Key;
    }

    public double GetAveragePointsPerMatch(IEnumerable<Match> matches)
    {
        var list = matches.ToList();
        if (list.Count == 0) return 0;

        var total = list.Sum(m =>
            m.HomeTeam.Goals.Sum(g => g.Score) +
            m.AwayTeam.Goals.Sum(g => g.Score));

        return (double)total / list.Count;
    }
}
