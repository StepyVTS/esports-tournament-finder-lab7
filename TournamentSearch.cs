internal sealed record SearchFilters(string? Query, string? Game, string? Format, DateOnly? From, DateOnly? To);

internal static class TournamentSearch
{
    public static IReadOnlyList<Tournament> Find(IEnumerable<Tournament> tournaments, SearchFilters filters)
            {
                var query = filters.Query?.Trim();
                var game = filters.Game?.Trim();
        var format = filters.Format?.Trim();
        return tournaments
            .Where(tournament => string.IsNullOrEmpty(game) || tournament.Game.Equals(game, StringComparison.OrdinalIgnoreCase))
            .Where(tournament => string.IsNullOrEmpty(format) || tournament.Format.Equals(format, StringComparison.OrdinalIgnoreCase))
            .Where(tournament => string.IsNullOrEmpty(query)
                    || tournament.Title.Contains(query, StringComparison.OrdinalIgnoreCase)
                    || tournament.Game.Contains(query, StringComparison.OrdinalIgnoreCase)).ToArray();
            }
}
