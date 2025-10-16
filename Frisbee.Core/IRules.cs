namespace Frisbee.Core;

public interface IRules
{
    string GetTopScorer(IEnumerable<Match> matches);             // joueur avec le plus de buts (occurrences)
    string GetBestDefense(IEnumerable<Match> matches);           // équipe ayant encaissé le moins de points
    string GetMostWinningTeam(IEnumerable<Match> matches);       // équipe ayant gagné le plus de matchs
    double GetAveragePointsPerMatch(IEnumerable<Match> matches); // stat avancée
}