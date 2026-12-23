internal sealed record SearchFilters(string? Query, string? Game, string? Format, DateOnly? From, DateOnly? To);

internal static class TournamentSearch
{
    public static IReadOnlyList<Tournament> Find(IEnumerable<Tournament> tournaments, SearchFilters filters) => tournaments.ToArray();
}
