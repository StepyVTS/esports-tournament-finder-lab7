internal static class TournamentDetails
{
    public static Tournament? FindById(IEnumerable<Tournament> tournaments, string id)
        => tournaments.FirstOrDefault(tournament => tournament.Id.Equals(id.Trim(), StringComparison.OrdinalIgnoreCase));
}
