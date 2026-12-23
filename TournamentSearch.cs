internal sealed record SearchFilters(string? Query, string? Game, string? Format, DateOnly? From, DateOnly? To);

internal static class TournamentSearch
{
    public static IReadOnlyList<Tournament> Find(IEnumerable<Tournament> tournaments, SearchFilters filters)
            {
                var query = filters.Query?.Trim();
                return tournaments.Where(tournament => string.IsNullOrEmpty(query)
                    || tournament.Title.Contains(query, StringComparison.OrdinalIgnoreCase)
                    || tournament.Game.Contains(query, StringComparison.OrdinalIgnoreCase)).ToArray();
            }
}
