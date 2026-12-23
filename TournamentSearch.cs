internal sealed record SearchFilters(string? Query, string? Game, string? Format, DateOnly? From, DateOnly? To);

internal static class TournamentSearch
{
    public static IReadOnlyList<Tournament> Find(IEnumerable<Tournament> tournaments, SearchFilters filters)
            {
                if (filters.From is DateOnly from && filters.To is DateOnly to && from > to)
            throw new ArgumentException("Дата окончания должна быть не раньше даты начала.", nameof(filters));

        var query = filters.Query?.Trim();
                var game = filters.Game?.Trim();
        var format = filters.Format?.Trim();
        return tournaments
            .Where(tournament => string.IsNullOrEmpty(game) || tournament.Game.Equals(game, StringComparison.OrdinalIgnoreCase))
            .Where(tournament => string.IsNullOrEmpty(format) || tournament.Format.Equals(format, StringComparison.OrdinalIgnoreCase))
            .Where(tournament => filters.From is null || tournament.StartsOn >= filters.From.Value)
            .Where(tournament => filters.To is null || tournament.StartsOn <= filters.To.Value)
            .Where(tournament => string.IsNullOrEmpty(query)
                    || tournament.Title.Contains(query, StringComparison.OrdinalIgnoreCase)
                    || tournament.Game.Contains(query, StringComparison.OrdinalIgnoreCase)).ToArray();
            }
}
