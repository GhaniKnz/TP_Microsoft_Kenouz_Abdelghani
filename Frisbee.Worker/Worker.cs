using System.Linq;
using Frisbee.Core;

namespace Frisbee.Worker;

public class WorkerService : BackgroundService
{
    private readonly ILogger<WorkerService> _logger;
    private readonly ITournamentProvider _provider;
    private readonly IRules _rules;

    public WorkerService(ILogger<WorkerService> logger, ITournamentProvider provider, IRules rules)
    {
        _logger = logger;
        _provider = provider;
        _rules = rules;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var matches = await _provider.GetMatches();
        if (matches is null || matches.Count == 0)
        {
            _logger.LogWarning("Aucun match reçu.");
            return;
        }

        // Log de contrôle : score & vainqueur de chaque match
        foreach (var m in matches)
        {
            var home = m.HomeTeam.Goals.Sum(g => g.Score);
            var away = m.AwayTeam.Goals.Sum(g => g.Score);
            var winner = home == away ? "Draw" : (home > away ? m.HomeTeam.Name : m.AwayTeam.Name);

            _logger.LogInformation("Match {Home} {HS} - {AS} {Away} => {Winner}",
                m.HomeTeam.Name, home, away, m.AwayTeam.Name, winner);
        }

        // Prix demandés
        var bestScorer = _rules.GetTopScorer(matches);
        var bestDefense = _rules.GetBestDefense(matches);
        var mostWins    = _rules.GetMostWinningTeam(matches);
        var avgPoints   = _rules.GetAveragePointsPerMatch(matches);

        _logger.LogInformation("Meilleur buteur : {Player}", bestScorer);
        _logger.LogInformation("Équipe ayant encaissé le moins de points : {Team}", bestDefense);
        _logger.LogInformation("Équipe ayant gagné le plus de matchs : {Team}", mostWins);
        _logger.LogInformation("Moyenne de points par match : {Avg:n2}", avgPoints);
    }
}